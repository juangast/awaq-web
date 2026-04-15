using web.Models;

namespace web.Services;

public interface ILoginServices
{
    Task<int> GetUserId(string Username, string Password);
}