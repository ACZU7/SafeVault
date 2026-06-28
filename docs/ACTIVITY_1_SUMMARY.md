# Activity 1: Secure Code Using Microsoft Copilot

In Activity 1, secure input validation and SQL injection prevention were added to SafeVault.

## Work completed

- Added username validation using an allow-list pattern.
- Added email validation using a proper email format check.
- Added HTML encoding to prevent XSS payloads from executing in the browser.
- Replaced unsafe SQL string concatenation with parameterized query objects.
- Added NUnit tests for SQL injection-style input and XSS payloads.

## Security result

The application now treats user input as data rather than executable SQL code, and user-generated output is encoded before being displayed in HTML.
