# Activity 2: Authentication and Authorization Using Microsoft Copilot

In Activity 2, authentication and role-based authorization were implemented for SafeVault.

## Work completed

- Added password hashing using PBKDF2 with a random salt.
- Added secure password verification using fixed-time comparison.
- Added login authentication through `AuthService`.
- Added RBAC checks through `AuthorizationService`.
- Protected admin-only features such as the Admin Dashboard.
- Added tests for valid login, invalid login, SQL injection-style login attempts, and role-based access control.

## Security result

Passwords are not stored as plain text, and access to protected features is restricted based on user role.
