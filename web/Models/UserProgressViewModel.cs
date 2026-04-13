using System.Globalization;
using web.Models;

namespace web.Models;

/// <summary>
/// Aggregates the progress of a list of minigames for the client that 
/// consumes the view-model. Exposes a iterable list of minigames to display their information individually.
/// </summary>
public class UserProgressViewModel {
    public string? UserName { get; set; }
    public string PicturePath { get; set; }
    public List<MinigameViewModel> Minigames { get; set; } = new();
 
    private float GetTotalPercentage(){

        if(Minigames.Count == 0) return 0;

        var percentages = Minigames
            .Where(m => m.PercentageCompleted() > 0)
            .Select(m => m.PercentageCompleted());

        if(!percentages.Any()) return 0;

        return percentages.Average();
    }

    private float GetTotalTime(){

        return Minigames
            .Where(m => m.HoursPlayed.HasValue)
            .Sum(m => (float)m.HoursPlayed!.Value);
    }

    /// <summary>
    /// Returns the total percentage completed as an average of every
    /// minigame which is present on the list.
    /// </summary>
    /// <returns>A string (ex. "50%")</returns>
     public string TotalPercentageAsString(){
        return GetTotalPercentage().ToString("0.#", CultureInfo.InvariantCulture) + "%";
    }

    /// <summary>   
    /// Returns the total number of hours and minutes played, 
    /// as the sum of the time spent on each minigame.
    /// </summary>
    /// <returns>A string (ex. "1 h, 15 min")</returns>
    public string TotalTimeAsString(){
        float hours = GetTotalTime();

        int h = (int)hours;
        int minutes = (int)((hours - h) * 60);

        return $"{h} h, {minutes} min";
    }

    public int Points(){
        return Minigames.Sum(m => m.Current) * 10;
    }
}