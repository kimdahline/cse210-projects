using System.Globalization;

public abstract class Activity
{
    private readonly DateOnly _date;
    private readonly int _minutes;

    protected Activity(DateOnly date, int minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes), "Activity duration must be greater than zero.");
        }

        _date = date;
        _minutes = minutes;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public virtual string GetSummary()
    {
        return $"{_date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)} {GetActivityName()} ({_minutes} min) - " +
               $"Distance: {GetDistance():0.0} miles, Speed: {GetSpeed():0.0} mph, " +
               $"Pace: {GetPace():0.0} min per mile";
    }

    protected int GetMinutes() => _minutes;

    protected abstract string GetActivityName();
}
