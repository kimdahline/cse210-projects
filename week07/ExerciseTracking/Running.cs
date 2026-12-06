public sealed class Running : Activity
{
    private readonly double _distanceMiles;

    public Running(DateOnly date, int minutes, double distanceMiles) : base(date, minutes)
    {
        if (distanceMiles <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceMiles), "Distance must be greater than zero.");
        }

        _distanceMiles = distanceMiles;
    }

    public override double GetDistance() => _distanceMiles;

    public override double GetSpeed() => GetDistance() / GetMinutes() * 60;

    public override double GetPace() => GetMinutes() / GetDistance();

    protected override string GetActivityName() => "Running";
}
