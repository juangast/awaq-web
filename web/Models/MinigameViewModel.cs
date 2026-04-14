using System.Globalization;
namespace web.Models;

/// <summary>
/// Represents a minigame and provides additional information 
/// related to the progress of the client that consumes it.
/// </summary>
public class MinigameViewModel {
    public string Name { get; init; }
    public string? Description { get; init; }
    public int Points { get; init; }
    public int Total { get; init; }
    public int Current { get; init; }
    public float? HoursPlayed { get; init; }

    /// <summary>
    /// Retrieves the number of hours and minutes played
    /// as a string.
    /// </summary>
    public string HoursPlayedAsString(){
        
        if (HoursPlayed == null) return "0 h";

        int hours = (int)HoursPlayed.Value;
        int minutes = (int)((HoursPlayed.Value - hours) * 60);

        return $"{hours} h, {minutes} min";
    }

    public float PercentageCompleted(){

        if(Total <= 0) return 100;

        return (float)Current / (float)Total * 100;
    }

    /// <summary>
    /// Retrieves the percentage completed
    /// as a string.
    /// </summary>
    public string PercentageCompletedAsString(){
        return PercentageCompleted().ToString("0.#", CultureInfo.InvariantCulture) + "%";
    }
}
