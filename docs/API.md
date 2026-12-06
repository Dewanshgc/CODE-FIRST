# HTTP API

| Method and path | Access | Successful response |
| --- | --- | --- |
| POST /api/auth/register | Anonymous | 201 profile |
| POST /api/auth/login | Anonymous | 200 accessToken, expiresAtUtc, user |
| GET /api/auth/me | Student, Teacher | 200 profile |
| GET /api/academic-records | Student, Teacher | 200 items, page, pageSize, total, statusCounts |
| GET /api/academic-records/{id} | Student, Teacher | 200 record |
| POST /api/academic-records | Teacher | 201 record and Location |
| PUT /api/academic-records/{id} | Teacher | 200 record |
| DELETE /api/academic-records/{id} | Teacher | 204 |

Use `page`, `pageSize` (default 10, max 100), `search`, and optional `status` on the list. Search matches the start of a title or subject. Results are sorted by ID descending. Total counts the matching rows. Status counts represent the full accessible collection.

Create accepts title, subject, optional description, and a status of Draft, Published or Archived. PUT accepts the same fields and a base64 rowVersion from GET or the latest successful mutation. DELETE uses an `If-Match` header containing the quoted base64 rowVersion. Use the updated version after an edit.

Validation errors return 400. Missing or invalid authentication returns 401, insufficient permissions 403, absent records 404, duplicate emails or stale row versions 409, rate limiting 429, and unexpected errors 500. Errors use ProblemDetails or ValidationProblemDetails.

## Swagger walkthrough

1. Open `/swagger` on the Development host.
2. Register distinct Student and Teacher accounts with name, ISO date of birth, designation, email, password and confirmPassword.
3. Log in as Teacher, copy the access token and paste it into **Authorize**. Swagger supplies the Bearer prefix.
4. Execute GET, then POST to create a Draft record. Get it by its generated ID.
5. PUT with a changed title and the rowVersion from GET. DELETE with the latest rowVersion in quotes in If-Match.
6. Log in as Student and authorize with that token. Verify GET succeeds and POST, PUT and DELETE return 403.
7. Clear Swagger authorization and repeat GET. Verify 401.

Import the [Postman collection](StudentTeacher.postman_collection.json) and [local environment](Local.postman_environment.json). Set environment values for the URL, account and password. Login captures the token in the environment. Create and update capture the record ID and row version.
The collection runner creates and deletes a record. Use a dedicated E2E host and a fresh Teacher registration email for each full run. Newman 6.2.1 verified all eight requests against the isolated SQL Server database.
