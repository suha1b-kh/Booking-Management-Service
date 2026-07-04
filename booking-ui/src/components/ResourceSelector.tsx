interface Props {
  value: string;
  onChange: (value: string) => void;
}

export function ResourceSelector({ value, onChange }: Props) {
  return (
    <div className="resource-selector">
      <label htmlFor="resource">View bookings for…</label>
      <input
        id="resource"
        className="mono"
        value={value}
        onChange={(e) => onChange(e.target.value)}
      />
    </div>
  );
}
