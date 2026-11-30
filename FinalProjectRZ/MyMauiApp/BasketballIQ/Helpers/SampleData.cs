using BasketballIQ.Models;

namespace BasketballIQ.Helpers;

/// <summary>נתוני דוגמה סטטיים. בשלב הבא יוחלפו בנתונים מהשרת.</summary>
public static class SampleData
{
    public static List<CategoryModel> GetCategories() => new()
    {
        new() { CategoryID = 1, Icon = "🟨", CategoryName = "עבירות אישיות",         Description = "מגע לא חוקי עם יריב" },
        new() { CategoryID = 2, Icon = "🟧", CategoryName = "עבירות טכניות",         Description = "התנהגות שאינה כוללת מגע" },
        new() { CategoryID = 3, Icon = "🟥", CategoryName = "עבירות בלתי ספורטיביות", Description = "מגע שאינו משחק לגיטימי בכדור" },
        new() { CategoryID = 4, Icon = "👟", CategoryName = "צעדים",                   Description = "תנועה עם כדור ביד" },
        new() { CategoryID = 5, Icon = "🏀", CategoryName = "כדרור",                   Description = "הובלת הכדור והפרות כדרור" },
        new() { CategoryID = 6, Icon = "⏱️", CategoryName = "שעון זריקות",             Description = "זמן ההתקפה המותר" },
        new() { CategoryID = 7, Icon = "🎯", CategoryName = "זריקות עונשין",           Description = "ביצוע זריקות מקו העונשין" },
        new() { CategoryID = 8, Icon = "↔️", CategoryName = "מצבי חוץ",                Description = "כדור שיצא מגבולות המגרש" },
    };

    public static Dictionary<int, string> GetRulesContent() => new()
    {
        [1] = "עבירה אישית היא עבירה של שחקן הכוללת מגע לא חוקי עם יריב, בין אם הכדור חי ובין אם מת. שחקן שביצע חמש עבירות (אישיות ו/או טכניות) חייב לעזוב את המגרש.",
        [2] = "עבירה טכנית היא עבירה ללא מגע, כגון התנהגות לא ספורטיבית כלפי שופט או יריב, או עבירה של מאמן או של שחקן ספסל. העונש: זריקת עונשין אחת.",
        [3] = "עבירה בלתי ספורטיבית היא עבירה אישית הכוללת מגע, שאינה ניסיון לגיטימי לשחק בכדור. העונש: זריקות עונשין והחזקת כדור. שחקן שביצע שתי עבירות כאלה נפסל.",
        [4] = "שחקן המחזיק בכדור חי רשאי להתקדם רק בהתאם למגבלות החוק. לאחר איסוף הכדור מותר לבצע עד שני צעדים לפני מסירה או זריקה.",
        [5] = "כדרור מתחיל כאשר שחקן המחזיק בכדור חי מפיל, דוחף או מקפיץ אותו, ומסתיים כאשר הוא נוגע בכדור בשתי ידיו. אסור לבצע כדרור שני לאחר סיום כדרור.",
        [6] = "לאחר השגת שליטה בכדור חי, על הקבוצה לבצע זריקה לסל בתוך 24 שניות. במצבים מסוימים השעון מתאפס ל-14 שניות.",
        [7] = "שחקן שהוענקו לו זריקות עונשין יזרוק מאחורי קו העונשין, בתוך חצי העיגול, ועליו לבצע את הזריקה בתוך חמש שניות מהרגע שקיבל את הכדור.",
        [8] = "הכדור יוצא מגבולות המגרש כאשר הוא נוגע בשחקן או באדם אחר העומד מחוץ לקו, או ברצפה או בעצם שמחוץ לגבולות. הקבוצה שלא נגעה בכדור אחרונה מקבלת אותו להחזרה.",
    };

    public static List<QuestionModel> GetQuestions() => new()
    {
        new()
        {
            QuestionID = 1, CategoryID = 1, Difficulty = "בינוני",
            QuestionText = "שחקן תוקף נמצא בעמדת זריקה לסל. שחקן מגן מבצע עליו עבירה לפני שהספיק לסיים את הזריקה, והכדור נכנס לסל. מהי ההחלטה הנכונה?",
            Explanation = "כאשר נעשית עבירה על שחקן בעמדת זריקה והסל נקלע, הסל תקף והשחקן מקבל זריקת עונשין אחת נוספת.",
            RuleReference = "FIBA – חוק 43 (זריקות עונשין)",
            Answers = new()
            {
                new() { AnswerID = 1, AnswerText = "הסל תקף ומוענקת זריקת עונשין אחת", IsCorrect = true },
                new() { AnswerID = 2, AnswerText = "הסל אינו תקף ומוענקות שתי זריקות עונשין" },
                new() { AnswerID = 3, AnswerText = "הסל תקף ללא זריקות עונשין" },
                new() { AnswerID = 4, AnswerText = "הסל אינו תקף וההתקפה ממשיכה בהחזרה מהקו" },
            }
        },
        new()
        {
            QuestionID = 2, CategoryID = 6, Difficulty = "קל",
            QuestionText = "כמה זמן יש לקבוצה לבצע זריקה לסל לאחר שהשיגה שליטה בכדור חי?",
            Explanation = "לאחר השגת שליטה בכדור חי יש לקבוצה 24 שניות לבצע ניסיון זריקה שנוגע בטבעת.",
            RuleReference = "FIBA – חוק 29 (חוק 24 השניות)",
            Answers = new()
            {
                new() { AnswerID = 5, AnswerText = "14 שניות" },
                new() { AnswerID = 6, AnswerText = "24 שניות", IsCorrect = true },
                new() { AnswerID = 7, AnswerText = "30 שניות" },
                new() { AnswerID = 8, AnswerText = "8 שניות" },
            }
        },
        new()
        {
            QuestionID = 3, CategoryID = 1, Difficulty = "קל",
            QuestionText = "לאחר כמה עבירות (אישיות וטכניות) שחקן חייב לעזוב את המגרש?",
            Explanation = "שחקן שביצע חמש עבירות, אישיות ו/או טכניות, חייב לעזוב את המגרש ולא ישתתף יותר במשחק.",
            RuleReference = "FIBA – חוק 41 (עבירות)",
            Answers = new()
            {
                new() { AnswerID = 9,  AnswerText = "ארבע עבירות" },
                new() { AnswerID = 10, AnswerText = "חמש עבירות", IsCorrect = true },
                new() { AnswerID = 11, AnswerText = "שש עבירות" },
                new() { AnswerID = 12, AnswerText = "שלוש עבירות" },
            }
        },
    };

    public static List<TestModel> GetTests() => new()
    {
        new() { TestID = 1, TestName = "מבחן מבוא לחוקה",   NumberOfQuestions = 10, TimeLimit = 10 },
        new() { TestID = 2, TestName = "מבחן עבירות",         NumberOfQuestions = 20, TimeLimit = 20 },
        new() { TestID = 3, TestName = "מבחן מסכם – חוקה מלאה", NumberOfQuestions = 40, TimeLimit = 45 },
    };

    public static List<VideoModel> GetVideos() => new()
    {
        new() { VideoID = 1, CategoryID = 1, VideoTitle = "עבירה על שחקן בעמדת זריקה",  VideoURL = "https://example.com/video1", Description = "מצב משחק שבו מתבצעת עבירה על שחקן בזמן הזריקה, וכיצד מכריעים." },
        new() { VideoID = 2, CategoryID = 4, VideoTitle = "צעדים – מתי זה נשרק?",       VideoURL = "https://example.com/video2", Description = "הדגמה של איסוף כדור ושני צעדים חוקיים מול הפרת צעדים." },
        new() { VideoID = 3, CategoryID = 8, VideoTitle = "מצבי חוץ – של מי הכדור?",     VideoURL = "https://example.com/video3", Description = "קביעת הקבוצה שמקבלת את הכדור לאחר שיצא מגבולות המגרש." },
    };

    public static List<TestHistoryModel> GetTestHistory() => new()
    {
        new() { TestName = "מבחן מבוא לחוקה", Date = new DateTime(2026, 10, 12), Score = 90 },
        new() { TestName = "מבחן עבירות",       Date = new DateTime(2026, 10, 26), Score = 75 },
        new() { TestName = "מבחן עבירות",       Date = new DateTime(2026, 11, 9),  Score = 80 },
    };
}