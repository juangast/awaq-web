using web.Models;
using Microsoft.AspNetCore.Mvc;
using web.Services;
using System.Text.Json;
using System.Diagnostics;

namespace web.Services;

public class HttpUserProgressService : IUserProgressService{

    private readonly HttpClient _httpClient;

    public HttpUserProgressService(HttpClient httpClient){
        _httpClient = httpClient;
    }

    public async Task<UserProgressViewModel> GetBySession(int id, string username, string picturePath){

        var userId = id;

        try{            
            var origin = "http://localhost:5001";
            var url = $"{origin}/progress/{userId}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            
            List<MinigameViewModel> minigames = await response.Content.ReadFromJsonAsync<List<MinigameViewModel>>();

            UserProgressViewModel progress = new UserProgressViewModel{
                UserName = username,
                PicturePath = picturePath,
                Minigames = minigames
            };
            
            return progress;
        }
        catch(Exception e){
            Console.WriteLine($"Error fetching user progress: {e.Message}");
            
            return new UserProgressViewModel{
                UserName = username,
                PicturePath = "default.png",
            };
        }
    }
}