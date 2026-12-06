import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import AcademicRecordTable from '../components/AcademicRecordTable';

const record = { academicRecordId: 1, title: 'Algebra', subject: 'Math', status: 'Published' };

function table(props) {
  render(<MemoryRouter><AcademicRecordTable {...props} /></MemoryRouter>);
}

test('renders items and teacher actions', () => {
  table({ records: [record], teacher: true });
  expect(screen.getByRole('row', { name: /Algebra/ })).toBeInTheDocument();
  expect(screen.getByRole('link', { name: 'View details' })).toHaveAttribute('href', '/records/1');
  expect(screen.getByRole('link', { name: 'Add record' })).toBeInTheDocument();
  expect(screen.getByRole('link', { name: 'Edit' })).toBeInTheDocument();
  expect(screen.getByRole('button', { name: 'Delete' })).toBeInTheDocument();
});

test('shows records without mutation controls for students', () => {
  table({ records: [record] });
  expect(screen.getByRole('link', { name: 'View details' })).toBeInTheDocument();
  expect(screen.queryByRole('link', { name: 'Add record' })).not.toBeInTheDocument();
  expect(screen.queryByRole('link', { name: 'Edit' })).not.toBeInTheDocument();
  expect(screen.queryByRole('button', { name: 'Delete' })).not.toBeInTheDocument();
});

test('shows loading feedback', () => {
  table({ loading: true });
  expect(screen.getByRole('status')).toHaveTextContent('Loading');
});

test('shows an empty result', () => {
  table({});
  expect(screen.getByText('No academic records found.')).toBeInTheDocument();
});

test('shows the API error', () => {
  table({ error: 'The service encountered an error.' });
  expect(screen.getByRole('alert')).toHaveTextContent('The service encountered an error.');
});