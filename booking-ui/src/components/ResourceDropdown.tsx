import { useEffect, useState } from 'react';
import { getResources } from '../api/bookingsApi';

interface Props {
  id: string;
  value: string;
  onChange: (value: string) => void;
}

export function ResourceDropdown({ id, value, onChange }: Props) {
  const [resources, setResources] = useState<string[]>([]);
  const [loaded, setLoaded] = useState(false);

  useEffect(() => {
    getResources()
      .then(setResources)
      .catch(() => {})
      .finally(() => setLoaded(true));
  }, []);

  if (!loaded) {
    return <input id={id} className="mono" value={value} disabled placeholder="Loading resources…" />;
  }

  if (resources.length === 0) {
    return (
      <input
        id={id}
        className="mono"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder="e.g. room-101"
        required
      />
    );
  }

  return (
    <select id={id} className="mono" value={value} onChange={(e) => onChange(e.target.value)} required>
      <option value="">Select a resource…</option>
      {resources.map((r) => (
        <option key={r} value={r}>{r}</option>
      ))}
    </select>
  );
}
