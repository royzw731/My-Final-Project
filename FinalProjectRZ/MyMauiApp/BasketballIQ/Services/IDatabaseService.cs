using BasketballIQ.Models;

namespace BasketballIQ.Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    Task<User?> GetUserAsync(string username);
    Task<AuthResult> RegisterUserAsync(User user, string password);
    Task<AuthResult> RegisterGuestAsync(User user, string password);
    Task<AuthResult> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);
    Task<bool> DoesEmailExistAsync(string email);

    Task<List<User>> GetAllUsersAsync();
    Task<AuthResult> UpdateOwnProfileAsync(string fullName, string email);
    Task<AuthResult> ChangeOwnPasswordAsync(string currentPassword, string newPassword);
    Task<AuthResult> AdminUpdateUserAsync(int userId, string fullName, string email, string role, bool isBlocked);
    Task<AuthResult> DeleteUserAsync(int userId);

    Task<List<CategoryModel>> GetCategoriesAsync();
    Task<int> SaveCategoryAsync(CategoryModel category);
    Task<int> DeleteCategoryAsync(CategoryModel category);

    Task<List<QuestionModel>> GetQuestionsAsync(QuestionFilterCriteria? criteria = null);
    Task<List<QuestionModel>> GetRandomQuestionsAsync(int count, int? categoryId = null);
    Task<QuestionModel?> GetQuestionAsync(int questionId);
    Task<int> SaveQuestionAsync(QuestionModel question);
    Task<int> DeleteQuestionAsync(QuestionModel question);

    Task<List<TestModel>> GetTestsAsync();
    Task<int> SaveTestAsync(TestModel test);
    Task<int> DeleteTestAsync(TestModel test);
    Task<int> SaveTestAttemptAsync(TestAttempt attempt);
    Task<List<TestAttempt>> GetTestAttemptsByUserAsync(int userId);
    Task<int> SaveUserAnswerAsync(UserAnswer answer);
    Task<List<UserAnswer>> GetUserAnswersAsync(int userId);

    Task<List<VideoModel>> GetVideosAsync(int? categoryId = null);
    Task<int> SaveVideoAsync(VideoModel video);
    Task<int> DeleteVideoAsync(VideoModel video);
}