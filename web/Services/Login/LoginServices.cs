using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json;
using web.Models;

namespace web.Services;

public class LoginServices: ILoginServices
{
    private readonly HttpClient _httpClient;

    public LoginServices(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<int> GetUserId(string Username_, string Password_)
    {
        var loginData = new UsuarioLogin
        {
            Username = Username_,
            Password = Password_
        };

        var response = await _httpClient.PostAsJsonAsync("login", loginData);
        
        var raw = await response.Content.ReadAsStringAsync();
        Console.WriteLine(raw);

        var responseObj = await response.Content.ReadFromJsonAsync<LoginResponse>();
        int result = responseObj.IdUsuario;

        return result;
    }
}