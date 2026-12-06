import { useCallback, useState } from 'react';
import { useLocation } from 'react-router-dom';
import AcademicRecordTable from '../components/AcademicRecordTable';
import { ConfirmationDialog, Pagination } from '../components/Controls';
import { useAuth } from '../context/AuthContext';
import { useResource } from '../hooks/useResource';
import { deleteRecord, listRecords } from '../services/school';
import { errorText } from '../utils/errors';

export default function Records({ dashboard = false }) {
  const { user } = useAuth();
  const { state } = useLocation();
  const teacher = user.role === 'Teacher';
  const [input, setInput] = useState('');
  const [query, setQuery] = useState({ page: 1, search: '' });
  const [revision, setRevision] = useState(0);
  const [selected, setSelected] = useState(null);
  const [busy, setBusy] = useState(false);
  const [deleteError, setDeleteError] = useState('');
  const [notice, setNotice] = useState(state?.message);
  const load = useCallback(signal => listRecords(query, signal), [query, revision]);
  const { data, loading, error } = useResource(load);

  async function remove() {
    setBusy(true);
    setDeleteError('');
    try {
      await deleteRecord(selected);
      setSelected(null);
      setNotice('Record deleted.');
      if (data?.items.length === 1 && query.page > 1) setQuery({ ...query, page: query.page - 1 });
      setRevision(value => value + 1);
    } catch (failure) {
      setDeleteError(errorText(failure));
      if (failure.response?.status === 409) setRevision(value => value + 1);
    } finally {
      setBusy(false);
    }
  }

  const counts = data?.statusCounts;
  return <>
    <header className="page-heading">
      <h1>{dashboard ? user.role + ' dashboard' : 'Academic records'}</h1>
      {dashboard && <p>Welcome, {user.name}.</p>}
    </header>
    {dashboard && teacher && <section className="metrics" aria-label="Record summary">
      {['Total records', 'Draft', 'Published', 'Archived'].map(label =>
        <div key={label}><span>{label}</span><strong>{counts ? label === 'Total records'
          ? Object.values(counts).reduce((sum, count) => sum + count, 0) : counts[label] ?? 0 : '—'}</strong></div>)}
    </section>}
    {notice && <p className="success" role="status">{notice}</p>}
    <section className="panel" aria-label="Available academic records">
      {dashboard && <h2>Academic records</h2>}
      <form className="search" onSubmit={event => { event.preventDefault(); setQuery({ page: 1, search: input.trim() }); }}>
        <label>Search records<input value={input} onChange={event => setInput(event.target.value)} maxLength={150} placeholder="Start of title or subject" /></label>
        <button type="submit">Search</button>
      </form>
      <AcademicRecordTable records={data?.items} loading={loading} error={error} teacher={teacher}
        onDelete={record => { setDeleteError(''); setSelected(record); }} />
      {data && <Pagination page={query.page} pageSize={data.pageSize} total={data.total}
        onChange={page => setQuery({ ...query, page })} />}
    </section>
    {selected && <ConfirmationDialog title={selected.title} onCancel={() => setSelected(null)} onConfirm={remove} busy={busy} error={deleteError} />}
  </>;
}
