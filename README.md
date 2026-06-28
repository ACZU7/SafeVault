# SafeVault Secure Web Application

SafeVault is a secure web application project focused on protecting sensitive user data. This repository combines three activities:

1. Writing secure code for input validation and SQL injection prevention.
2. Implementing authentication and authorization using role-based access control (RBAC).
3. Debugging and resolving security issues such as SQL injection and cross-site scripting (XSS).

## Project structure

```text
SafeVault_Final_Project/
├── src/SafeVault/
│   ├── Data/
│   ├── Models/
│   ├── Security/
│   └── Services/
├── tests/SafeVault.Tests/
├── docs/
├── webform.html
├── database.sql
├── SafeVault.sln
└── README.md
```

## Security features implemented

### Input validation

The `InputValidator` class validates usernames and email addresses. Usernames must follow a safe allow-list pattern, and email addresses must follow a valid email format. Suspicious SQL injection patterns are rejected.

### SQL injection prevention

The `SafeUserQueries` class uses parameterized query patterns. User input is stored separately in parameters such as `@Username`, instead of being joined directly into SQL strings.

### XSS prevention

The application uses HTML encoding before rendering user-generated content. This prevents script tags and malicious HTML from being executed by the browser.

### Authentication

The `AuthService` verifies usernames and passwords. Passwords are hashed using PBKDF2 with a random salt, so plain-text passwords are not stored.

### Authorization and RBAC

The `AuthorizationService` restricts access based on user roles. For example, only users with the `admin` role can access the Admin Dashboard.

## Tests included

The project includes NUnit tests for:

- SQL injection attempts
- XSS payloads
- Secure parameterized query usage
- Valid and invalid login attempts
- SQL injection-style login attempts
- Admin and user role access control
- Safe rendering of user-generated comments

Run tests with:

```bash
dotnet test
```

Note: The tests require the .NET SDK. If you run them in Visual Studio or VS Code with .NET installed, the NUnit tests should execute normally.

## GitHub deployment steps

1. Create a new public GitHub repository named `SafeVault`.
2. Upload all files from this folder.
3. Commit the files using the commit message `Initial commit`.
4. Copy the repository URL and submit it for review.

Optional command-line steps:

```bash
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/SafeVault.git
git push -u origin main
```

## Summary of vulnerabilities and fixes

The main vulnerabilities identified were unsafe SQL string concatenation, weak input validation, and unsafe rendering of user-generated content. These issues were fixed by using parameterized queries, validating input with allow-list rules, hashing passwords securely, enforcing RBAC, and encoding output before displaying it in HTML. Microsoft Copilot assisted by generating secure code patterns, suggesting tests for SQL injection and XSS, and helping debug weaknesses in authentication and authorization logic.
