import { useEffect, useRef } from 'react';

export function FormInput({ label, id, ...props }) {
  return <label htmlFor={id}>{label}<input id={id} name={id} {...props} /></label>;
}

export function LoadingSpinner() { return <p className="loading" role="status">Loading…</p>; }
export function ErrorMessage({ children }) { return children ? <p role="alert" className="error">{children}</p> : null; }
export function EmptyState() { return <p className="empty">No academic records found.</p>; }
export function StatusBadge({ status }) { return <span className={'badge ' + status.toLowerCase()}>{status}</span>; }

export function Pagination({ page, pageSize, total, onChange }) {
  const pages = Math.max(1, Math.ceil(total / pageSize));
  return <nav className="pagination" aria-label="Record pages">
    <button disabled={page <= 1} onClick={() => onChange(page - 1)}>Previous</button>
    <span>Page {page} of {pages}</span>
    <button disabled={page >= pages} onClick={() => onChange(page + 1)}>Next</button>
  </nav>;
}

export function ConfirmationDialog({ title, onCancel, onConfirm, busy, error }) {
  const dialog = useRef(null);
  useEffect(() => { dialog.current.showModal(); }, []);
  return <dialog ref={dialog} aria-labelledby="delete-heading" onCancel={event => {
    event.preventDefault();
    if (!busy) onCancel();
  }}>
    <h2 id="delete-heading">Delete academic record?</h2>
    <p>{title} will be permanently deleted.</p>
    <ErrorMessage>{error}</ErrorMessage>
    <div className="actions">
      <button autoFocus disabled={busy} onClick={onCancel}>Cancel</button>
      <button className="danger" disabled={busy} onClick={onConfirm}>Confirm deletion</button>
    </div>
  </dialog>;
}