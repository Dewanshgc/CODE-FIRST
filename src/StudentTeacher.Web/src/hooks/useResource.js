import { useEffect, useState } from 'react';
import { errorText } from '../utils/errors';

export function useResource(load) {
  const [state, setState] = useState({ loading: true });
  useEffect(() => {
    const controller = new AbortController();
    setState({ loading: true });
    load(controller.signal).then(data => {
      if (!controller.signal.aborted) setState({ data, loading: false });
    }).catch(error => {
      if (!controller.signal.aborted) setState({ error: errorText(error), loading: false });
    });
    return () => controller.abort();
  }, [load]);
  return state;
}