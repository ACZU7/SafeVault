CREATE TABLE Users (
    UserID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(100) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(50) NOT NULL DEFAULT 'user'
);

-- Example secure query pattern:
-- SELECT UserID, Username, Email, PasswordHash, Role
-- FROM Users
-- WHERE Username = @Username;
