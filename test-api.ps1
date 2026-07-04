<#
    test-api.ps1 — concurrency + edge-case smoke tests against the running API.

    Prereq: the API is running on $BaseUrl against POSTGRES (concurrency is a no-op on the
    in-memory provider). Start it with:
        dotnet run --project src/BookingManagement.Api --launch-profile http

    Run:
        powershell -ExecutionPolicy Bypass -File .\test-api.ps1
        powershell -File .\test-api.ps1 -BaseUrl http://localhost:5000 -Concurrency 10
#>

param(
    [string]$BaseUrl = "http://localhost:5000",
    [int]$Concurrency = 8
)

Add-Type -AssemblyName System.Net.Http
# .NET Framework's HttpClient throttles to 2 connections per host by default - raise it so the
# concurrency test actually fires in parallel.
[System.Net.ServicePointManager]::DefaultConnectionLimit = 100

$client = [System.Net.Http.HttpClient]::new()

# Use a unique base year per run so repeated runs don't collide on the same resource+window.
# Resources must already exist in the DB (seeded as room-101, room-102, room-202).
$year = (Get-Date).Year + (Get-Random -Minimum 10 -Maximum 9990)

$script:pass = 0
$script:fail = 0

function Post($path, $body) {
    $content = [System.Net.Http.StringContent]::new($body, [System.Text.Encoding]::UTF8, 'application/json')
    $resp = $client.PostAsync("$BaseUrl$path", $content).Result
    [pscustomobject]@{
        Status = [int]$resp.StatusCode
        Body   = $resp.Content.ReadAsStringAsync().Result
    }
}

function Get-Json($path) {
    $resp = $client.GetAsync("$BaseUrl$path").Result
    if ([int]$resp.StatusCode -ne 200) { return $null }
    $resp.Content.ReadAsStringAsync().Result | ConvertFrom-Json
}

function Booking($resource, $user, $startUtc, $endUtc) {
    @{ resourceId = $resource; userId = $user; startDateTime = $startUtc; endDateTime = $endUtc } | ConvertTo-Json -Compress
}

function Assert-Eq($name, $expected, $actual) {
    if ($expected -eq $actual) {
        Write-Host ("  PASS  {0}  (got {1})" -f $name, $actual) -ForegroundColor Green
        $script:pass++
    } else {
        Write-Host ("  FAIL  {0}  (expected {1}, got {2})" -f $name, $expected, $actual) -ForegroundColor Red
        $script:fail++
    }
}

# sanity: is the API up?
try { $client.GetAsync("$BaseUrl/api/bookings").Result | Out-Null }
catch { Write-Host "API not reachable at $BaseUrl - is it running?" -ForegroundColor Red; exit 1 }

Write-Host "`n=== 1. Concurrency: $Concurrency parallel identical bookings ===" -ForegroundColor Cyan
$raceRes = "room-101"
$raceBody = Booking $raceRes "racer" "$($year)-01-05T09:00:00Z" "$($year)-01-05T10:00:00Z"
$tasks = @()
foreach ($i in 1..$Concurrency) {
    $content = [System.Net.Http.StringContent]::new($raceBody, [System.Text.Encoding]::UTF8, 'application/json')
    $tasks += $client.PostAsync("$BaseUrl/api/bookings", $content)
}
[System.Threading.Tasks.Task]::WaitAll([System.Threading.Tasks.Task[]]$tasks)
$codes = $tasks | ForEach-Object { [int]$_.Result.StatusCode }
$created = ($codes | Where-Object { $_ -eq 201 }).Count
$conflicts = ($codes | Where-Object { $_ -eq 409 }).Count
$serialization = ($codes | Where-Object { $_ -eq 500 }).Count
Write-Host ("  results: {0}" -f ($codes -join ', '))
Write-Host ("  201={0}  409={1}  500={2}" -f $created, $conflicts, $serialization)
Assert-Eq "exactly one booking created" 1 $created
$actualCount = (Get-Json "/api/bookings?resourceId=$raceRes&includeCancelled=true&pageSize=100").totalCount
Assert-Eq "only one row persisted (no double-book)" 1 $actualCount

Write-Host "`n=== 2. Half-open rule: adjacent booking is allowed ===" -ForegroundColor Cyan
$adjRes = "room-101"
Assert-Eq "first booking 09-10" 201 (Post "/api/bookings" (Booking $adjRes "a" "$($year)-01-06T09:00:00Z" "$($year)-01-06T10:00:00Z")).Status
Assert-Eq "adjacent booking 10-11 allowed" 201 (Post "/api/bookings" (Booking $adjRes "b" "$($year)-01-06T10:00:00Z" "$($year)-01-06T11:00:00Z")).Status

Write-Host "`n=== 3. Overlap variants are rejected (409) ===" -ForegroundColor Cyan
$ovRes = "room-101"
Post "/api/bookings" (Booking $ovRes "base" "$($year)-01-07T09:00:00Z" "$($year)-01-07T10:00:00Z") | Out-Null
Assert-Eq "partial overlap 09:30-10:30" 409 (Post "/api/bookings" (Booking $ovRes "x" "$($year)-01-07T09:30:00Z" "$($year)-01-07T10:30:00Z")).Status
Assert-Eq "new contains existing 08:30-11:00" 409 (Post "/api/bookings" (Booking $ovRes "x" "$($year)-01-07T08:30:00Z" "$($year)-01-07T11:00:00Z")).Status
Assert-Eq "contained within 09:15-09:45" 409 (Post "/api/bookings" (Booking $ovRes "x" "$($year)-01-07T09:15:00Z" "$($year)-01-07T09:45:00Z")).Status
Assert-Eq "exact same window" 409 (Post "/api/bookings" (Booking $ovRes "x" "$($year)-01-07T09:00:00Z" "$($year)-01-07T10:00:00Z")).Status

Write-Host "`n=== 4. Cancelled booking does not block ===" -ForegroundColor Cyan
$cxRes = "room-102"
$toCancel = Post "/api/bookings" (Booking $cxRes "c" "$($year)-01-08T09:00:00Z" "$($year)-01-08T10:00:00Z")
$cancelId = ($toCancel.Body | ConvertFrom-Json).id
Assert-Eq "cancel returns 204" 204 (Post "/api/bookings/$cancelId/cancel" $null).Status
Assert-Eq "overlapping a cancelled one is allowed" 201 (Post "/api/bookings" (Booking $cxRes "d" "$($year)-01-08T09:30:00Z" "$($year)-01-08T10:30:00Z")).Status

Write-Host "`n=== 5. Different resource, same window is allowed ===" -ForegroundColor Cyan
Post "/api/bookings" (Booking "room-101" "u" "$($year)-01-09T09:00:00Z" "$($year)-01-09T10:00:00Z") | Out-Null
Assert-Eq "same window, other resource" 201 (Post "/api/bookings" (Booking "room-102" "u" "$($year)-01-09T09:00:00Z" "$($year)-01-09T10:00:00Z")).Status

Write-Host "`n=== 6. Validation (400) ===" -ForegroundColor Cyan
Assert-Eq "end <= start" 400 (Post "/api/bookings" (Booking "room-101" "u" "$($year)-01-10T10:00:00Z" "$($year)-01-10T10:00:00Z")).Status
Assert-Eq "non-UTC datetime (no Z)" 400 (Post "/api/bookings" (Booking "room-101" "u" "$($year)-01-10T09:00:00" "$($year)-01-10T10:00:00")).Status
Assert-Eq "empty resource" 400 (Post "/api/bookings" (Booking "" "u" "$($year)-01-10T09:00:00Z" "$($year)-01-10T10:00:00Z")).Status

Write-Host "`n=== 7. Recurring: expansion + reject-all ===" -ForegroundColor Cyan
$recRes = "room-202"
$recBody = @{
    resourceId = $recRes; userId = "r"; startTime = "09:00:00"; endTime = "10:00:00"
    frequency = "Daily"; interval = 1; seriesStartDate = "$($year)-02-01"; seriesEndDate = "$($year)-02-05"
} | ConvertTo-Json -Compress
$rec = Post "/api/bookings/recurring" $recBody
Assert-Eq "series created (201)" 201 $rec.Status
Assert-Eq "expanded to 5 occurrences" 5 ($rec.Body | ConvertFrom-Json).count
Assert-Eq "re-submitting same series is rejected (409)" 409 (Post "/api/bookings/recurring" $recBody).Status
$recCount = (Get-Json "/api/bookings?resourceId=$recRes&includeCancelled=true&pageSize=100").totalCount
Assert-Eq "reject-all: still only 5 rows" 5 $recCount

Write-Host "`n=== 8. Not found vs empty-id validation ===" -ForegroundColor Cyan
$missingId = [guid]::NewGuid().ToString()
Assert-Eq "cancel unknown (valid) id -> 404" 404 (Post "/api/bookings/$missingId/cancel" $null).Status
Assert-Eq "cancel empty guid -> 400 (validator)" 400 (Post "/api/bookings/00000000-0000-0000-0000-000000000000/cancel" $null).Status

Write-Host "`n=== 9. Recurring validation (400) ===" -ForegroundColor Cyan
Assert-Eq "series end before start" 400 (Post "/api/bookings/recurring" (@{ resourceId = "room-202"; userId = "r"; startTime = "09:00:00"; endTime = "10:00:00"; frequency = "Daily"; interval = 1; seriesStartDate = "$($year)-02-10"; seriesEndDate = "$($year)-02-01" } | ConvertTo-Json -Compress)).Status
Assert-Eq "end time before start time" 400 (Post "/api/bookings/recurring" (@{ resourceId = "room-202"; userId = "r"; startTime = "10:00:00"; endTime = "09:00:00"; frequency = "Daily"; interval = 1; seriesStartDate = "$($year)-02-01"; seriesEndDate = "$($year)-02-05" } | ConvertTo-Json -Compress)).Status
Assert-Eq "series horizon over 366 days" 400 (Post "/api/bookings/recurring" (@{ resourceId = "room-202"; userId = "r"; startTime = "09:00:00"; endTime = "10:00:00"; frequency = "Daily"; interval = 1; seriesStartDate = "$($year)-01-01"; seriesEndDate = "$($year + 1)-06-01" } | ConvertTo-Json -Compress)).Status

Write-Host "`n==================== SUMMARY ====================" -ForegroundColor Cyan
Write-Host ("  PASSED: {0}" -f $script:pass) -ForegroundColor Green
if ($script:fail -gt 0) { Write-Host ("  FAILED: {0}" -f $script:fail) -ForegroundColor Red }
else { Write-Host "  FAILED: 0" -ForegroundColor Green }
$client.Dispose()
if ($script:fail -gt 0) { exit 1 } else { exit 0 }
