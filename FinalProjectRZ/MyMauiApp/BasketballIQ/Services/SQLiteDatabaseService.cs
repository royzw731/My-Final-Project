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
        {
            await db.InsertAllAsync(new[]
            {
                new CategoryModel { CategoryName = "חוקי יסוד", Description = "הרכב הקבוצה, ניקוד ומהלך המשחק הבסיסי" },
                new CategoryModel { CategoryName = "עבירות והפרות", Description = "הליכות, דריבל כפול ועבירות אישיות" },
                new CategoryModel { CategoryName = "זמנים ושעון", Description = "שעון התקפה וחוק שלוש השניות" }
            });
        }

 
        if (await db.Table<QuestionModel>().CountAsync() == 0)
        {
            var categories = await db.Table<CategoryModel>().ToListAsync();
            int basics = categories.First(c => c.CategoryName == "חוקי יסוד").CategoryID;
            int fouls = categories.First(c => c.CategoryName == "עבירות והפרות").CategoryID;
            int timing = categories.First(c => c.CategoryName == "זמנים ושעון").CategoryID;

            await AddQuestionAsync(db, basics,
                "כמה שחקנים מכל קבוצה נמצאים במגרש בו-זמנית?", Easy,
                "בכל קבוצה יש חמישה שחקנים על המגרש בכל רגע נתון, והשאר ממתינים על הספסל.",
                "חוקי FIBA – הרכב הקבוצה",
                ("4", false), ("5", true), ("6", false), ("7", false));

            await AddQuestionAsync(db, basics,
                "כמה נקודות מקבלת קבוצה על קליעה מחוץ לקשת (קו השלוש)?", Easy,
                "קליעה מחוץ לקשת שווה שלוש נקודות, וקליעה מתוך הקשת שווה שתיים.",
                "חוקי FIBA – ניקוד",
                ("1", false), ("2", false), ("3", true), ("4", false));

            await AddQuestionAsync(db, fouls,
                "מהי \"הליכה\" (Traveling)?", Medium,
                "הליכה היא ביצוע יותר מדי צעדים עם הכדור ביד, בלי לדרדר אותו.",
                "חוקי FIBA – הליכה",
                ("ביצוע יותר מדי צעדים עם הכדור ביד ללא דריבל", true),
                ("דריבל בשתי ידיים בו-זמנית", false),
                ("יציאת הכדור אל מחוץ לקווי המגרש", false),
                ("שהייה באזור הצבוע יותר משלוש שניות", false));

            await AddQuestionAsync(db, fouls,
                "לפי חוקי FIBA, כמה עבירות אישיות פוסלות שחקן מהמשך המשחק?", Hard,
                "ב-FIBA שחקן שצבר חמש עבירות יוצא מהמשחק. ב-NBA המספר הוא שש.",
                "חוקי FIBA – עבירות אישיות",
                ("3", false), ("4", false), ("5", true), ("6", false));

            await AddQuestionAsync(db, timing,
                "לפי חוקי FIBA, בתוך כמה שניות על ההתקפה לזרוק לסל?", Medium,
                "לקבוצה בהתקפה יש 24 שניות לבצע זריקה שמגיעה לטבעת.",
                "חוקי FIBA – שעון התקפה",
                ("14", false), ("24", true), ("30", false), ("35", false));

            await AddQuestionAsync(db, timing,
                "מה קובע חוק שלוש השניות?", Medium,
                "שחקן התקפה אינו רשאי להישאר באזור הצבוע של היריב יותר משלוש שניות רצופות כשהקבוצה שלו שולטת בכדור.",
                "חוקי FIBA – שלוש שניות",
                ("שחקן התקפה לא יישאר באזור הצבוע יותר משלוש שניות רצופות", true),
                ("יש לבצע החלפה כל שלוש שניות", false),
                ("יש לעבור את חצי המגרש בתוך שלוש שניות", false),
                ("אסור לדרדר את הכדור יותר משלוש שניות", false));
        }

   
        if (await db.Table<TestModel>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new[]
            {
                new TestModel { TestName = "מבחן מקדים", NumberOfQuestions = 4, TimeLimit = 5 },
                new TestModel { TestName = "מבחן חוקי הכדורסל המלא", NumberOfQuestions = 6, TimeLimit = 10 }
            });
        }

     
        if (await db.Table<VideoModel>().CountAsync() == 0)
        {
            var categories = await db.Table<CategoryModel>().ToListAsync();
            int basics = categories.First(c => c.CategoryName == "חוקי יסוד").CategoryID;
            int fouls = categories.First(c => c.CategoryName == "עבירות והפרות").CategoryID;
            int timing = categories.First(c => c.CategoryName == "זמנים ושעון").CategoryID;

         
            await db.InsertAllAsync(new[]
            {
                new VideoModel
                {
                    VideoTitle = "חוקי הכדורסל למתחילים",
                    VideoURL = "https://www.youtube.com/results?search_query=basketball+rules+for+beginners",
                    Description = "סקירה כללית של חוקי המשחק",
                    CategoryID = basics
                },
                new VideoModel
                {
                    VideoTitle = "הליכה ודריבל כפול",
                    VideoURL = "https://www.youtube.com/results?search_query=basketball+traveling+double+dribble",
                    Description = "הסבר על ההבדל בין הליכה לדריבל כפול",
                    CategoryID = fouls
                },
                new VideoModel
                {
                    VideoTitle = "שעון התקפה וחוק שלוש השניות",
                    VideoURL = "https://www.youtube.com/results?search_query=basketball+shot+clock+three+seconds+rule",
                    Description = "הסבר על חוקי הזמן במשחק",
                    CategoryID = timing
                }
            });
        }
    }

    private static async Task AddQuestionAsync(
        SQLiteAsyncConnection db, int categoryId, string text, string difficulty,
        string explanation, string ruleReference,
        params (string Text, bool IsCorrect)[] answers)
    {
        var question = new QuestionModel
        {
            QuestionText = text,
            Difficulty = difficulty,
            Explanation = explanation,
            RuleReference = ruleReference,
            CategoryID = categoryId
        };
        await db.InsertAsync(question);

        await db.InsertAllAsync(answers.Select(a => new AnswerModel
        {
            QuestionID = question.QuestionID,
            AnswerText = a.Text,
            IsCorrect = a.IsCorrect
        }));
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

    public async Task<AuthResult> RegisterUserAsync(User user, string password)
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
        user.Role = UserRoles.Registered; 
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

        return AuthResult.Ok(user, $"ברוך הבא, {user.FullName}");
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