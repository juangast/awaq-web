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
    Name = "Memoria de Parejas",
    Description = "Encuentra las parejas de cartas lo más rápido posible.",
    HoursPlayed = 1.5f,
    PercentageCompleted = 80f
});

progress.Minigames.Add(new MinigameViewModel
{
    Name = "Constructor de Palabras",
    Description = "Forma palabras usando letras aleatorias.",
    HoursPlayed = 2.0f,
    PercentageCompleted = 60f
});

progress.Minigames.Add(new MinigameViewModel
{
    Name = "Rompecabezas Numérico",
    Description = "Ordena los números en la secuencia correcta.",
    HoursPlayed = 0.75f,
    PercentageCompleted = 40f
});

progress.Minigames.Add(new MinigameViewModel
{
    Name = "Prueba de Reacción",
    Description = "Pon a prueba tu velocidad de reacción.",
    HoursPlayed = 0.5f,
    PercentageCompleted = 90f
});

progress.Minigames.Add(new MinigameViewModel
{
    Name = "Buscador de Patrones",
    Description = "Identifica patrones visuales rápidamente.",
    HoursPlayed = 1.25f,
    PercentageCompleted = 70f
});

        return progress;
    }

}