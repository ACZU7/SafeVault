# SafeVault Final Submission Summary

For this project, I created a GitHub-ready SafeVault codebase that combines all three activities. The project includes secure input validation, SQL injection prevention, authentication, authorization, vulnerability debugging, and security tests.

In Activity 1, I used Microsoft Copilot to generate secure input validation and SQL injection prevention code. The application validates usernames and email addresses, rejects suspicious input, and uses parameterized query patterns so user input is not directly added into SQL commands.

In Activity 2, I used Copilot to implement authentication and authorization. Passwords are hashed securely using PBKDF2 with a random salt. The login system verifies credentials without storing plain-text passwords. Role-based access control was also added, so only admin users can access the Admin Dashboard while normal users are restricted from admin features.

In Activity 3, I used Copilot to debug and resolve security vulnerabilities. The main issues identified were SQL injection risks from unsafe queries, XSS risks from unsafe output handling, and weak validation. These were fixed by using parameterized queries, validating input, encoding user-generated content before rendering it in HTML, and adding extra tests for attack scenarios.

The project also includes NUnit tests to verify security. The tests simulate SQL injection attempts, XSS payloads, invalid login attempts, and unauthorized access attempts. These tests confirm that the SafeVault application handles common security threats more safely.
