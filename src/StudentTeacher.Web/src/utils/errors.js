export function errorText(error) {
  const response = error?.response;
  if (!response) return 'Could not reach the service. Try again.';
  if (response.status === 403) return 'Access denied.';
  if (response.status >= 500) return 'The service encountered an error. Try again.';
  if (response.status === 429) return 'Too many attempts. Wait a minute and try again.';
  return Object.values(response.data?.errors ?? {}).flat().join(' ')
    || response.data?.detail || response.data?.title || 'The request could not be completed.';
}