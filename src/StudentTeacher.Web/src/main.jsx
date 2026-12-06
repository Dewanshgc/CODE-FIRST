import React from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { api } from './api/client';
import App from './App';
import './styles/base.css';

api.defaults.baseURL = import.meta.env.VITE_API_URL || '/api';
createRoot(document.getElementById('root')).render(<React.StrictMode><BrowserRouter><App /></BrowserRouter></React.StrictMode>);