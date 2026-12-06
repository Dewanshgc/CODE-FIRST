import { ErrorMessage, LoadingSpinner } from '../components/Controls';
import { useResource } from '../hooks/useResource';
import { profile } from '../services/school';

export default function Profile() {
  const { data, loading, error } = useResource(profile);
  return <><h1>My profile</h1>{loading && <LoadingSpinner />}<ErrorMessage>{error}</ErrorMessage>
    {data && <dl className="panel prose"><dt>Name</dt><dd>{data.name}</dd><dt>Email</dt><dd>{data.email}</dd>
      <dt>Date of birth</dt><dd>{data.dateOfBirth}</dd><dt>Designation</dt><dd>{data.role}</dd></dl>}
  </>;
}