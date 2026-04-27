using web.Models;

namespace web.Services;

public interface ILoginServices
{
    Task<LoginResponse> GetUserId(string Username, string Password);
}