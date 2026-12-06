# Security

- ASP.NET Core PasswordHasher<User> creates salted password hashes and verifies credentials. Profiles and records use response DTOs. Passwords and tokens are omitted from application logs.
- The JWT uses HS256 with a cryptographically generated key. The API checks issuer, audience, signature, algorithm, expiration and the role claim. Each authenticated request checks the active account and matching role.
- Authorization policies gate all academic mutations. Student and Teacher role names are allowlisted. Request DTOs exclude creator identity and password hashes. The API derives record creator ID from the validated principal.
- Data Annotations validate request shape. Services check date of birth, designation and record fields. EF parameterizes values, and SQL constraints enforce valid persisted roles, statuses and email uniqueness.
- Start with a generated key in .NET User Secrets or the `Jwt__SigningKey` environment variable. User Secrets stores values outside the project for local development.
- Use HTTPS. Development CORS is restricted to the configured Vite origin. The integrated IIS Express site makes same-origin requests.
- Register and login share a fixed window of 20 requests per client IP per minute on each API instance. A distributed service would need coordinated limits.
- Exception responses omit internals. RowVersion prevents silently overwriting or deleting a record changed by another request.
- Development enables Teacher self-registration for the assignment. Production defaults to disabled. In production, unrestricted Teacher registration grants elevated permissions and should be replaced with a controlled provisioning flow.
- Logging out or refreshing clears the in-memory browser session. A previously issued JWT remains usable until expiry while the account stays active with the same role. There is no token revocation list or refresh-token flow.
- Assignment scope includes shared academic records and self-registration. Production deployments would additionally need identity lifecycle controls, access auditing, a production secrets store and a deployment-specific data and permissions review.