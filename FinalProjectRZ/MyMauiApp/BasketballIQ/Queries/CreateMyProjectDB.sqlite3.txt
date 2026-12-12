-- =====================================================
-- Basketball IQ - Create database (SQLite)
-- Run order matters: parent tables first, then child tables.
-- =====================================================
PRAGMA foreign_keys = ON;

-- 1. Users (roles: Guest / Registered / Admin)
CREATE TABLE IF NOT EXISTS Users (
    UserID        INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName      TEXT    NOT NULL,
    Username      TEXT    NOT NULL UNIQUE,
    Email         TEXT    NOT NULL UNIQUE,
    UserType      TEXT,
    Role          TEXT    NOT NULL DEFAULT 'Registered',
    PasswordHash  TEXT    NOT NULL,
    Salt          TEXT    NOT NULL,
    CreatedAt     TEXT    NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX IF NOT EXISTS IX_Users_Role ON Users(Role);

-- 2. Categories
CREATE TABLE IF NOT EXISTS Categories (
    CategoryID    INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName  TEXT    NOT NULL UNIQUE,
    Description   TEXT
);

-- 3. Questions (FK -> Categories)
CREATE TABLE IF NOT EXISTS Questions (
    QuestionID    INTEGER PRIMARY KEY AUTOINCREMENT,
    QuestionText  TEXT    NOT NULL,
    Difficulty    TEXT,
    Explanation   TEXT,
    RuleReference TEXT,
    CategoryID    INTEGER NOT NULL,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
CREATE INDEX IF NOT EXISTS IX_Questions_CategoryID ON Questions(CategoryID);

-- 4. Answers (FK -> Questions)
CREATE TABLE IF NOT EXISTS Answers (
    AnswerID      INTEGER PRIMARY KEY AUTOINCREMENT,
    QuestionID    INTEGER NOT NULL,
    AnswerText    TEXT    NOT NULL,
    IsCorrect     INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (QuestionID) REFERENCES Questions(QuestionID)
);
CREATE INDEX IF NOT EXISTS IX_Answers_QuestionID ON Answers(QuestionID);

-- 5. Tests
CREATE TABLE IF NOT EXISTS Tests (
    TestID             INTEGER PRIMARY KEY AUTOINCREMENT,
    TestName           TEXT    NOT NULL,
    NumberOfQuestions  INTEGER NOT NULL,
    TimeLimit          INTEGER NOT NULL            -- minutes
);

-- 6. TestAttempts (FK -> Users, Tests)
CREATE TABLE IF NOT EXISTS TestAttempts (
    AttemptID     INTEGER PRIMARY KEY AUTOINCREMENT,
    UserID        INTEGER NOT NULL,
    TestID        INTEGER NOT NULL,
    Score         INTEGER NOT NULL DEFAULT 0,
    StartTime     TEXT    NOT NULL,
    EndTime       TEXT,
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (TestID) REFERENCES Tests(TestID)
);
CREATE INDEX IF NOT EXISTS IX_TestAttempts_UserID ON TestAttempts(UserID);
CREATE INDEX IF NOT EXISTS IX_TestAttempts_TestID ON TestAttempts(TestID);

-- 7. UserAnswers (FK -> Users, Questions, Answers, TestAttempts)
--    AttemptID is NULL when the answer was given in practice mode.
CREATE TABLE IF NOT EXISTS UserAnswers (
    UserAnswerID  INTEGER PRIMARY KEY AUTOINCREMENT,
    UserID        INTEGER NOT NULL,
    QuestionID    INTEGER NOT NULL,
    AnswerID      INTEGER,
    AttemptID     INTEGER,
    IsCorrect     INTEGER NOT NULL DEFAULT 0,
    AnsweredAt    TEXT    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserID)     REFERENCES Users(UserID),
    FOREIGN KEY (QuestionID) REFERENCES Questions(QuestionID),
    FOREIGN KEY (AnswerID)   REFERENCES Answers(AnswerID),
    FOREIGN KEY (AttemptID)  REFERENCES TestAttempts(AttemptID)
);
CREATE INDEX IF NOT EXISTS IX_UserAnswers_UserID     ON UserAnswers(UserID);
CREATE INDEX IF NOT EXISTS IX_UserAnswers_QuestionID ON UserAnswers(QuestionID);

-- 8. Videos (FK -> Categories)
CREATE TABLE IF NOT EXISTS Videos (
    VideoID       INTEGER PRIMARY KEY AUTOINCREMENT,
    VideoTitle    TEXT    NOT NULL,
    VideoURL      TEXT    NOT NULL,
    Description   TEXT,
    CategoryID    INTEGER,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
CREATE INDEX IF NOT EXISTS IX_Videos_CategoryID ON Videos(CategoryID);

-- ---------- Seed data ----------
INSERT OR IGNORE INTO Categories (CategoryID, CategoryName, Description) VALUES
 (1, 'עבירות אישיות', 'מגע לא חוקי עם יריב'),
 (2, 'עבירות טכניות', 'התנהגות שאינה כוללת מגע'),
 (3, 'עבירות בלתי ספורטיביות', 'מגע שאינו משחק לגיטימי בכדור'),
 (4, 'צעדים', 'תנועה עם כדור ביד'),
 (5, 'כדרור', 'הובלת הכדור והפרות כדרור'),
 (6, 'שעון זריקות', 'זמן ההתקפה המותר'),
 (7, 'זריקות עונשין', 'ביצוע זריקות מקו העונשין'),
 (8, 'מצבי חוץ', 'כדור שיצא מגבולות המגרש');

INSERT OR IGNORE INTO Tests (TestID, TestName, NumberOfQuestions, TimeLimit) VALUES
 (1, 'מבחן מבוא לחוקה', 10, 10),
 (2, 'מבחן עבירות', 20, 20),
 (3, 'מבחן מסכם – חוקה מלאה', 40, 45);