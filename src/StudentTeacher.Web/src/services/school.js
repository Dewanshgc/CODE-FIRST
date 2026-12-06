import { api } from '../api/client';
const data = promise => promise.then(response => response.data);
export const login = input => data(api.post('/auth/login', input));
export const register = input => data(api.post('/auth/register', input));
export const profile = () => data(api.get('/auth/me'));
export const listRecords = (params, signal) => data(api.get('/academic-records', { params, signal }));
export const readRecord = (id, signal) => data(api.get('/academic-records/' + id, { signal }));
export const saveRecord = (id, input) => data(id
  ? api.put('/academic-records/' + id, input)
  : api.post('/academic-records', input));
export const deleteRecord = record => api.delete('/academic-records/' + record.academicRecordId, {
  headers: { 'If-Match': '"' + record.rowVersion + '"' }
});