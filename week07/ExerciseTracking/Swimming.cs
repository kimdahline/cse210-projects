public sealed class Swimming : Activity
{
    private const double MilesPerMeter = 0.00062;
    private readonly int _laps;

    public Swimming(DateOnly date, int minutes, int laps) : base(date, minutes)
    {
        if (laps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(laps), "Lap count must be greater than zero.");
        }

        _laps = laps;
    }

    public override double GetDistance() => _laps * 50 * MilesPerMeter;

    public override double GetSpeed() => GetDistance() / GetMinutes() * 60;

    public override double GetPace() => GetMinutes() / GetDistance();

    protected override string GetActivityName() => "Swimming";
}
