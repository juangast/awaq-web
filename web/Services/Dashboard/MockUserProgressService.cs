using web.Models;
using Microsoft.AspNetCore.Mvc;
using web.Services;


namespace web.Services;

public class MockUserProgressService : IUserProgressService{

    /// <summary>
    /// Hardcoded data to test consumers while a real API is integrated
    /// to the current project.
    /// </summary>
    /// <param name="session">Ignored: we do not work with sessions yet.</param>
    /// <returns></returns>
    public async Task<UserProgressViewModel> GetBySession(string id, string username){
        
        await Task.Delay(500); // Artificial latency to test asynchronous behaviour.

        var progress = new UserProgressViewModel();

        progress.UserName = username;
        progress.PicturePath = "student2.webp";
        progress.Points = 150;
        
        progress.Minigames.Add(new MinigameViewModel
        {
            Name = "Memory Match",
            Description = "Match pairs of cards as fast as possible.",
            HoursPlayed = 1.5f,
            PercentageCompleted = 80f
        });

        progress.Minigames.Add(new MinigameViewModel
        {
            Name = "Word Builder",
            Description = "Create words from random letters.",
            HoursPlayed = 2.0f,
            PercentageCompleted = 60f
        });

        progress.Minigames.Add(new MinigameViewModel
        {
            Name = "Number Puzzle",
            Description = "Arrange numbers in the correct order.",
            HoursPlayed = 0.75f,
            PercentageCompleted = 40f
        });

        progress.Minigames.Add(new MinigameViewModel
        {
            Name = "Reaction Test",
            Description = "Test your reaction speed.",
            HoursPlayed = 0.5f,
            PercentageCompleted = 90f
        });

        progress.Minigames.Add(new MinigameViewModel
        {
            Name = "Pattern Finder",
            Description = "Identify visual patterns quickly.",
            HoursPlayed = 1.25f,
            PercentageCompleted = 70f
        });

        return progress;
    }

}