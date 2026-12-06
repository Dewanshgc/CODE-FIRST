import axios from 'axios';

let token;
let expire = () => {};
export const setAccessToken = value => { token = value; };
export const setExpiryHandler = callback => { expire = callback; };
export const api = axios.create({ baseURL: '/api', timeout: 15000 });

api.interceptors.request.use(config => {
  if (token && !config.url.startsWith('/auth/login') && !config.url.startsWith('/auth/register')) {
    config.headers.Authorization = 'Bearer ' + token;
  }
  return config;
});

api.interceptors.response.use(response => response, error => {
  const authHeader = error.config?.headers?.Authorization;
  if (error.response?.status === 401 && token && authHeader === 'Bearer ' + token) expire();
  return Promise.reject(error);
});