namespace web.Models;

/// <summary>
/// Represents a minigame and provides additional information 
/// related to the progress of the client that consumes it.
/// </summary>
public class MinigameViewModel {
    public string Name { get; init; }
    public string? Description { get; init; }
    public float? HoursPlayed { get; init; }
    public float? PercentageCompleted { get; init; }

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

    /// <summary>
    /// Retrieves the percentage completed
    /// as a string.
    /// </summary>
    public string PercentageCompletedAsString(){

        if (PercentageCompleted == null) return "0%";

        return $"{PercentageCompleted.Value:0.#}%";
    }
}
