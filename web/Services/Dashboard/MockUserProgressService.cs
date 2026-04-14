using web.Models;
using web.Services;


namespace web.Services;

public class MockUserProgressService : IUserProgressService{

    /// <summary>
    /// Hardcoded data to test consumers while a real API is integrated
    /// to the current project.
    /// </summary>
    /// <param name="id">User ID from session.</param>
    /// <param name="username">Username from session.</param>
    /// <param name="picturePath">Picture path from session.</param>
    /// <returns></returns>
    public async Task<UserProgressViewModel> GetBySession(int id, string username, string picturePath){
        
        var userId = id;


        await Task.Delay(500); // Artificial latency to test asynchronous behaviour.

        var progress = new UserProgressViewModel();

        progress.UserName = username;
        progress.PicturePath = picturePath;
        
     progress.Minigames.Add(new MinigameViewModel
    {
        Name = "Memoria de Parejas",
        Description = "Encuentra las parejas de cartas lo más rápido posible.",
        HoursPlayed = 1.5f,
    });

    progress.Minigames.Add(new MinigameViewModel
    {
        Name = "Constructor de Palabras",
        Description = "Forma palabras usando letras aleatorias.",
        HoursPlayed = 2.0f,
    });

    progress.Minigames.Add(new MinigameViewModel
    {
        Name = "Rompecabezas Numérico",
        Description = "Ordena los números en la secuencia correcta.",
        HoursPlayed = 0.75f,
    });

    progress.Minigames.Add(new MinigameViewModel
    {
        Name = "Prueba de Reacción",
        Description = "Pon a prueba tu velocidad de reacción.",
        HoursPlayed = 0.5f,
    });

    progress.Minigames.Add(new MinigameViewModel
    {
        Name = "Buscador de Patrones",
        Description = "Identifica patrones visuales rápidamente.",
        HoursPlayed = 1.25f,
    });

        return progress;
    }

}