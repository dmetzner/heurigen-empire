using UnityEngine;

public class CustomTime
{
    public const int HoursPerDay = 24;
    public const int MinutesPerHour = 60;
    public const int SecondsPerHour = 60;

    public int Days;
    public int Hours;
    public int Minutes;
    public int Seconds;

    public static float GetTimeInSeconds(float timeInPercent)
    {
        return timeInPercent * HoursPerDay * MinutesPerHour * SecondsPerHour;
    }

    public static float GetTimeInPercent(float hours)
    {
        return hours / HoursPerDay;
    }

    public void UpdateTime(float currentTimeInPercent)
    {
        var timeInSeconds = GetTimeInSeconds(currentTimeInPercent);
        Hours = Mathf.FloorToInt(timeInSeconds / (MinutesPerHour * SecondsPerHour));
        timeInSeconds -= Hours * MinutesPerHour * SecondsPerHour;
        Minutes = Mathf.FloorToInt(timeInSeconds / SecondsPerHour);
        timeInSeconds -= Minutes * SecondsPerHour;
        Seconds = Mathf.FloorToInt(timeInSeconds);
    }

    public void IncrementDays()
    {
        Days++;
    }
}