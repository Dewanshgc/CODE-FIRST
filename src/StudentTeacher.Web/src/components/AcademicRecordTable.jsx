import { Link } from 'react-router-dom';
import { EmptyState, ErrorMessage, LoadingSpinner, StatusBadge } from './Controls';

export default function AcademicRecordTable({ records = [], loading, error, teacher, onDelete }) {
  return <>
    {teacher && <div className="table-actions"><Link className="primary" to="/records/new">Add record</Link></div>}
    {loading ? <LoadingSpinner /> : error ? <ErrorMessage>{error}</ErrorMessage> : records.length === 0 ? <EmptyState /> :
      <div className="table-scroll"><table>
        <thead><tr><th>Title</th><th>Subject</th><th>Status</th><th>Actions</th></tr></thead>
        <tbody>{records.map(record => <tr key={record.academicRecordId}>
          <th scope="row">{record.title}</th><td>{record.subject}</td><td><StatusBadge status={record.status} /></td>
          <td><div className="actions">
            <Link to={'/records/' + record.academicRecordId}>View details</Link>
            {teacher && <>
              <Link to={'/records/' + record.academicRecordId + '/edit'}>Edit</Link>
              <button className="text-danger" onClick={() => onDelete(record)}>Delete</button>
            </>}
          </div></td>
        </tr>)}</tbody>
      </table></div>}
  </>;
}