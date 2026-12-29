using BasketballIQ.Helpers;
using BasketballIQ.Models;
using SQLite;

namespace BasketballIQ.Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private const string Easy = "קל";
    private const string Medium = "בינוני";
    private const string Hard = "קשה";

    private SQLiteAsyncConnection? _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_connection != null)
                return;

            var connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

            await connection.CreateTableAsync<User>();
            await connection.CreateTableAsync<CategoryModel>();
            await connection.CreateTableAsync<QuestionModel>();
            await connection.CreateTableAsync<AnswerModel>();
            await connection.CreateTableAsync<TestModel>();
            await connection.CreateTableAsync<TestAttempt>();
            await connection.CreateTableAsync<UserAnswer>();
            await connection.CreateTableAsync<VideoModel>();

            await SeedInitialDataAsync(connection);

            _connection = connection;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private static async Task SeedInitialDataAsync(SQLiteAsyncConnection db)
    {
        if (await db.Table<User>().CountAsync() == 0)
        {
            var (hash, salt) = PasswordHasher.HashPassword("Admin123!");
            await db.InsertAsync(new User
            {
                FullName = "מנהל המערכת",
                Username = "admin",
                Email = "admin@basketballiq.com",
                UserType = "מנהל",
                Role = UserRoles.Admin,
                PasswordHash = hash,
                Salt = salt
            });
        }

        if (await db.Table<CategoryModel>().CountAsync() == 0)
            await db.InsertAllAsync(SampleData.GetCategories());

        if (await db.Table<QuestionModel>().CountAsync() == 0)
        {
            var questions = SampleData.GetQuestions();
            var answers = new List<AnswerModel>();

            foreach (var question in questions)
            {
                await db.InsertAsync(question);
                foreach (var answer in question.Answers)
                {
                    answer.QuestionID = question.QuestionID;
                    answers.Add(answer);
                }
            }

            await db.InsertAllAsync(answers);
        }

        if (await db.Table<TestModel>().CountAsync() == 0)
            await db.InsertAllAsync(SampleData.GetTests());

        if (await db.Table<VideoModel>().CountAsync() == 0)
            await db.InsertAllAsync(SampleData.GetVideos());
    }

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        string normalized = (username ?? string.Empty).Trim().ToLower();

        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == normalized)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();
        string normalized = (username ?? string.Empty).Trim().ToLower();

        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == normalized)
            .CountAsync() > 0;
    }

    public async Task<bool> DoesEmailExistAsync(string email)
    {
        await InitializeAsync();
        string normalized = (email ?? string.Empty).Trim().ToLower();

        return await _connection!.Table<User>()
            .Where(u => u.Email.ToLower() == normalized)
            .CountAsync() > 0;
    }

    public Task<AuthResult> RegisterUserAsync(User user, string password) =>
        InsertSelfRegisteredUserAsync(user, password, UserRoles.Registered);

    public async Task<AuthResult> RegisterGuestAsync(User user, string password)
    {
        user.FullName = (user.FullName ?? string.Empty).Trim();
        user.Username = (user.Username ?? string.Empty).Trim();
        user.Email = (user.Email ?? string.Empty).Trim();

        if (user.FullName.Length == 0 || user.Username.Length < 3 || user.Email.Length == 0)
            return AuthResult.Fail("יש למלא שם מלא, שם משתמש (3 תווים לפחות) ואימייל");

        if (!IsValidPassword(password ?? string.Empty))
            return AuthResult.Fail("הסיסמה חייבת להכיל לפחות 6 תווים, כולל אות וספרה");

        return await InsertSelfRegisteredUserAsync(user, password!, UserRoles.Guest);
    }

    private async Task<AuthResult> InsertSelfRegisteredUserAsync(User user, string password, string role)
    {
        await InitializeAsync();

        user.Username = user.Username.Trim();
        user.Email = user.Email.Trim();

        if (await DoesUserExistAsync(user.Username))
            return AuthResult.Fail("שם המשתמש כבר קיים במערכת");

        if (await DoesEmailExistAsync(user.Email))
            return AuthResult.Fail("כתובת האימייל כבר רשומה במערכת");

        var (hash, salt) = PasswordHasher.HashPassword(password);
        user.PasswordHash = hash;
        user.Salt = salt;
        user.Role = role;
        user.IsBlocked = false;
        user.CreatedAt = DateTime.Now;

        try
        {
            int rows = await _connection!.InsertAsync(user);
            return rows > 0
                ? AuthResult.Ok(user, "ההרשמה הושלמה בהצלחה")
                : AuthResult.Fail("ההרשמה נכשלה, נסו שוב");
        }
        catch (SQLiteException)
        {
            return AuthResult.Fail("אירעה שגיאה בשמירת המשתמש במסד הנתונים");
        }
    }

    public async Task<AuthResult> ValidateUserAsync(string username, string password)
    {
        var user = await GetUserAsync(username);

        if (user == null || !PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
            return AuthResult.Fail("שם משתמש או סיסמה שגויים");

        if (user.IsBlocked)
            return AuthResult.Fail("החשבון חסום. פנו למנהל המערכת");

        return AuthResult.Ok(user, $"ברוך הבא, {user.FullName}");
    }

    private static void RequireAdmin()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("פעולה זו מותרת למנהל מערכת בלבד");
    }

    private static void RequireLoggedIn()
    {
        if (!AppSession.IsLoggedIn)
            throw new UnauthorizedAccessException("יש להתחבר כדי לבצע פעולה זו");
    }

    private static bool IsValidPassword(string password) =>
        password.Length >= 6 && password.Any(char.IsLetter) && password.Any(char.IsDigit);

    public async Task<List<User>> GetAllUsersAsync()
    {
        RequireAdmin();
        await InitializeAsync();
        return await _connection!.Table<User>().OrderBy(u => u.Username).ToListAsync();
    }

    public async Task<AuthResult> UpdateOwnProfileAsync(string fullName, string email)
    {
        RequireLoggedIn();
        await InitializeAsync();

        var me = AppSession.CurrentUser!;
        email = (email ?? string.Empty).Trim();
        var normalizedEmail = email.ToLower();

        if (await _connection!.Table<User>()
                .Where(u => u.Email.ToLower() == normalizedEmail && u.UserID != me.UserID)
                .CountAsync() > 0)
            return AuthResult.Fail("כתובת האימייל כבר רשומה במערכת");

        me.FullName = fullName.Trim();
        me.Email = email;
        await _connection.UpdateAsync(me);

        AppSession.Refresh(me);
        return AuthResult.Ok(me, "הפרטים נשמרו");
    }

    public async Task<AuthResult> ChangeOwnPasswordAsync(string currentPassword, string newPassword)
    {
        RequireLoggedIn();
        await InitializeAsync();

        var me = AppSession.CurrentUser!;

        if (!PasswordHasher.Verify(currentPassword, me.PasswordHash, me.Salt))
            return AuthResult.Fail("הסיסמה הנוכחית שגויה");

        if (!IsValidPassword(newPassword))
            return AuthResult.Fail("הסיסמה החדשה חייבת להכיל לפחות 6 תווים, כולל אות וספרה");

        var (hash, salt) = PasswordHasher.HashPassword(newPassword);
        me.PasswordHash = hash;
        me.Salt = salt;
        await _connection!.UpdateAsync(me);

        return AuthResult.Ok(me, "הסיסמה עודכנה");
    }

    public async Task<AuthResult> AdminUpdateUserAsync(int userId, string fullName, string email, string role, bool isBlocked)
    {
        RequireAdmin();
        await InitializeAsync();

        var me = AppSession.CurrentUser!;
        bool isSelf = userId == me.UserID;

        if (isSelf && (isBlocked || role != UserRoles.Admin))
            return AuthResult.Fail("מנהל מערכת אינו יכול לחסום את עצמו או להסיר לעצמו הרשאת מנהל");

        if (role is not (UserRoles.Admin or UserRoles.Registered or UserRoles.Guest))
            return AuthResult.Fail("תפקיד לא חוקי");

        var user = await _connection!.Table<User>().Where(u => u.UserID == userId).FirstOrDefaultAsync();
        if (user is null)
            return AuthResult.Fail("המשתמש לא נמצא");

        email = (email ?? string.Empty).Trim();
        var normalizedEmail = email.ToLower();

        if (await _connection.Table<User>()
                .Where(u => u.Email.ToLower() == normalizedEmail && u.UserID != userId)
                .CountAsync() > 0)
            return AuthResult.Fail("כתובת האימייל כבר רשומה במערכת");

        user.FullName = fullName.Trim();
        user.Email = email;
        user.Role = role;
        user.IsBlocked = isBlocked;
        await _connection.UpdateAsync(user);

        AppSession.Refresh(user);
        return AuthResult.Ok(user, "המשתמש עודכן");
    }

    public async Task<AuthResult> DeleteUserAsync(int userId)
    {
        RequireAdmin();
        await InitializeAsync();

        if (userId == AppSession.CurrentUser!.UserID)
            return AuthResult.Fail("מנהל מערכת אינו יכול למחוק את חשבונו");

        await _connection!.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM UserAnswers WHERE UserID = ?", userId);
            conn.Execute("DELETE FROM TestAttempts WHERE UserID = ?", userId);
            conn.Execute("DELETE FROM Users WHERE UserID = ?", userId);
        });

        return new AuthResult { IsSuccess = true, Message = "המשתמש נמחק" };
    }

    public async Task<List<CategoryModel>> GetCategoriesAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<CategoryModel>().ToListAsync();
    }

    public async Task<int> SaveCategoryAsync(CategoryModel category)
    {
        await InitializeAsync();
        return category.CategoryID != 0
            ? await _connection!.UpdateAsync(category)
            : await _connection!.InsertAsync(category);
    }

    public async Task<int> DeleteCategoryAsync(CategoryModel category)
    {
        await InitializeAsync();
        int categoryId = category.CategoryID;
        int rows = 0;

        await _connection!.RunInTransactionAsync(conn =>
        {
            conn.Execute(
                "DELETE FROM Answers WHERE QuestionID IN (SELECT QuestionID FROM Questions WHERE CategoryID = ?)",
                categoryId);
            conn.Execute("DELETE FROM Questions WHERE CategoryID = ?", categoryId);
            conn.Execute("DELETE FROM Videos WHERE CategoryID = ?", categoryId);
            rows = conn.Delete(category);
        });

        return rows;
    }

    public async Task<List<QuestionModel>> GetQuestionsAsync(QuestionFilterCriteria? criteria = null)
    {
        await InitializeAsync();

        var query = _connection!.Table<QuestionModel>();
        if (criteria?.SelectedCategoryID is int categoryId)
            query = query.Where(q => q.CategoryID == categoryId);

        var questions = await query.ToListAsync();

        string search = criteria?.SearchText?.Trim() ?? string.Empty;
        if (search.Length > 0)
        {
            questions = questions
                .Where(q => q.QuestionText.Contains(search, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        questions = criteria?.SortBy switch
        {
            QuestionSortOption.Difficulty => questions
                .OrderBy(q => DifficultyOrder(q.Difficulty))
                .ThenBy(q => q.QuestionID)
                .ToList(),
            QuestionSortOption.Alphabetical => questions
                .OrderBy(q => q.QuestionText, StringComparer.CurrentCulture)
                .ToList(),
            _ => questions
        };

        await LoadAnswersAsync(questions);
        return questions;
    }

    public async Task<List<QuestionModel>> GetRandomQuestionsAsync(int count, int? categoryId = null)
    {
        var questions = await GetQuestionsAsync(new QuestionFilterCriteria { SelectedCategoryID = categoryId });
        return questions.OrderBy(_ => Random.Shared.Next()).Take(count).ToList();
    }

    public async Task<QuestionModel?> GetQuestionAsync(int questionId)
    {
        await InitializeAsync();

        var question = await _connection!.Table<QuestionModel>()
            .Where(q => q.QuestionID == questionId)
            .FirstOrDefaultAsync();

        if (question != null)
            await LoadAnswersAsync(new List<QuestionModel> { question });

        return question;
    }

    public async Task<int> SaveQuestionAsync(QuestionModel question)
    {
        await InitializeAsync();
        int rows = 0;

        await _connection!.RunInTransactionAsync(conn =>
        {
            rows = question.QuestionID != 0 ? conn.Update(question) : conn.Insert(question);

            var keepIds = question.Answers
                .Where(a => a.AnswerID != 0)
                .Select(a => a.AnswerID)
                .ToList();

            var existing = conn.Table<AnswerModel>()
                .Where(a => a.QuestionID == question.QuestionID)
                .ToList();

            foreach (var old in existing.Where(a => !keepIds.Contains(a.AnswerID)))
                conn.Delete(old);

            foreach (var answer in question.Answers)
            {
                answer.QuestionID = question.QuestionID;
                if (answer.AnswerID != 0)
                    conn.Update(answer);
                else
                    conn.Insert(answer);
            }
        });

        return rows;
    }

    public async Task<int> DeleteQuestionAsync(QuestionModel question)
    {
        await InitializeAsync();
        int questionId = question.QuestionID;
        int rows = 0;

        await _connection!.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Answers WHERE QuestionID = ?", questionId);
            rows = conn.Delete(question);
        });

        return rows;
    }

    private async Task LoadAnswersAsync(List<QuestionModel> questions)
    {
        if (questions.Count == 0)
            return;

        var answers = await _connection!.Table<AnswerModel>().ToListAsync();
        var byQuestion = answers.ToLookup(a => a.QuestionID);

        foreach (var question in questions)
            question.Answers = byQuestion[question.QuestionID].ToList();
    }

    private static int DifficultyOrder(string difficulty) => difficulty switch
    {
        Easy => 0,
        Medium => 1,
        Hard => 2,
        _ => 3
    };

    public async Task<List<TestModel>> GetTestsAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<TestModel>().ToListAsync();
    }

    public async Task<int> SaveTestAsync(TestModel test)
    {
        await InitializeAsync();
        return test.TestID != 0
            ? await _connection!.UpdateAsync(test)
            : await _connection!.InsertAsync(test);
    }

    public async Task<int> DeleteTestAsync(TestModel test)
    {
        await InitializeAsync();
        int testId = test.TestID;
        int rows = 0;

        await _connection!.RunInTransactionAsync(conn =>
        {
            conn.Execute(
                "DELETE FROM UserAnswers WHERE AttemptID IN (SELECT AttemptID FROM TestAttempts WHERE TestID = ?)",
                testId);
            conn.Execute("DELETE FROM TestAttempts WHERE TestID = ?", testId);
            rows = conn.Delete(test);
        });

        return rows;
    }

    public async Task<int> SaveTestAttemptAsync(TestAttempt attempt)
    {
        await InitializeAsync();
        return attempt.AttemptID != 0
            ? await _connection!.UpdateAsync(attempt)
            : await _connection!.InsertAsync(attempt);
    }

    public async Task<List<TestAttempt>> GetTestAttemptsByUserAsync(int userId)
    {
        await InitializeAsync();
        return await _connection!.Table<TestAttempt>()
            .Where(a => a.UserID == userId)
            .OrderByDescending(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<int> SaveUserAnswerAsync(UserAnswer answer)
    {
        await InitializeAsync();
        return answer.UserAnswerID != 0
            ? await _connection!.UpdateAsync(answer)
            : await _connection!.InsertAsync(answer);
    }

    public async Task<List<UserAnswer>> GetUserAnswersAsync(int userId)
    {
        await InitializeAsync();
        return await _connection!.Table<UserAnswer>()
            .Where(a => a.UserID == userId)
            .ToListAsync();
    }

    public async Task<List<VideoModel>> GetVideosAsync(int? categoryId = null)
    {
        await InitializeAsync();

        var query = _connection!.Table<VideoModel>();
        if (categoryId is int id)
            query = query.Where(v => v.CategoryID == id);

        return await query.ToListAsync();
    }

    public async Task<int> SaveVideoAsync(VideoModel video)
    {
        await InitializeAsync();
        return video.VideoID != 0
            ? await _connection!.UpdateAsync(video)
            : await _connection!.InsertAsync(video);
    }

    public async Task<int> DeleteVideoAsync(VideoModel video)
    {
        await InitializeAsync();
        return await _connection!.DeleteAsync(video);
    }
}