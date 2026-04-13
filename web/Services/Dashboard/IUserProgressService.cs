using web.Models;

namespace web.Services;

/// <summary>
/// Service port defining the contract for getting an user's progress.
/// It anticipates asynchronous tasks (API calls, database queries, etc).
/// </summary>
public interface IUserProgressService {

    /// <summary>
    /// Returns a "Promise" that retrieves an user's progress on resolution.
    /// </summary>
    Task<UserProgressViewModel> GetBySession(int id, string username, string picturePath);
}