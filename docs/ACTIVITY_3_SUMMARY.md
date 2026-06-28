# Activity 3: Debugging and Resolving Security Issues Using Microsoft Copilot

In Activity 3, the SafeVault codebase was reviewed and debugged for remaining security vulnerabilities.

## Vulnerabilities identified

1. SQL injection risk from unsafe string concatenation in database queries.
2. XSS risk from rendering user-generated content directly in HTML.
3. Weak input validation that could allow malicious characters or scripts.
4. Missing tests for attack scenarios.

## Fixes applied

- Replaced unsafe SQL construction with parameterized query patterns.
- Added HTML encoding before rendering user-generated content.
- Strengthened username and email validation.
- Added authentication checks using hashed passwords.
- Added RBAC authorization checks for admin and finance features.
- Added NUnit tests for SQL injection, XSS, invalid login, unauthorized access, and role-based access.

## How Copilot assisted

Microsoft Copilot was used to suggest secure validation functions, parameterized query patterns, authentication logic, authorization checks, and NUnit test cases. Copilot also helped identify where insecure input handling and unsafe output rendering could lead to SQL injection or XSS vulnerabilities.
