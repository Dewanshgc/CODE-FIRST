import { useCallback, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { ErrorMessage, FormInput, LoadingSpinner, StatusBadge } from '../components/Controls';
import { useAuth } from '../context/AuthContext';
import { useResource } from '../hooks/useResource';
import { readRecord, saveRecord } from '../services/school';
import { errorText } from '../utils/errors';

export function RecordDetails() {
  const { id } = useParams();
  const { user } = useAuth();
  const load = useCallback(signal => readRecord(id, signal), [id]);
  const { data, loading, error } = useResource(load);
  return <><Link to="/records">Back to records</Link><h1>Record details</h1>
    {loading && <LoadingSpinner />}<ErrorMessage>{error}</ErrorMessage>
    {data && <article className="panel prose">
      <h2>{data.title}</h2><StatusBadge status={data.status} />
      <dl><dt>Subject</dt><dd>{data.subject}</dd><dt>Description</dt><dd>{data.description || 'No description provided.'}</dd></dl>
      {user.role === 'Teacher' && <Link className="primary" to={'/records/' + id + '/edit'}>Edit record</Link>}
    </article>}
  </>;
}

export function EditRecord() {
  const { id } = useParams();
  const load = useCallback(signal => readRecord(id, signal), [id]);
  const { data, loading, error } = useResource(load);
  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage>{error}</ErrorMessage>;
  return <RecordForm key={id} record={data} />;
}

export function RecordForm({ record }) {
  const navigate = useNavigate();
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  async function submit(event) {
    event.preventDefault();
    const values = Object.fromEntries(new FormData(event.currentTarget));
    setBusy(true);
    setError('');
    try {
      await saveRecord(record?.academicRecordId, { ...values, rowVersion: record?.rowVersion });
      navigate('/records', { state: { message: record ? 'Record updated.' : 'Record created.' } });
    } catch (failure) {
      setError(errorText(failure));
    } finally {
      setBusy(false);
    }
  }

  return <><h1>{record ? 'Edit academic record' : 'Create academic record'}</h1>
    <section className="panel record-form">
      <ErrorMessage>{error}</ErrorMessage>
      <form onSubmit={submit}>
        <FormInput label="Title" id="title" required maxLength={150} defaultValue={record?.title} />
        <FormInput label="Subject" id="subject" required maxLength={100} defaultValue={record?.subject} />
        <label>Status<select name="status" defaultValue={record?.status ?? 'Draft'}>
          <option>Draft</option><option>Published</option><option>Archived</option>
        </select></label>
        <label>Description<textarea name="description" rows={5} maxLength={1000} defaultValue={record?.description ?? ''} /></label>
        <div className="actions"><button type="submit" className="primary" disabled={busy}>Save record</button><Link to="/records">Cancel</Link></div>
      </form>
    </section>
  </>;
}