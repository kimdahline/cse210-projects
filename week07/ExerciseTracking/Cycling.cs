public sealed class Cycling : Activity
{
    private readonly double _speedMph;

    public Cycling(DateOnly date, int minutes, double speedMph) : base(date, minutes)
    {
        if (speedMph <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(speedMph), "Speed must be greater than zero.");
        }

        _speedMph = speedMph;
    }

    public override double GetDistance() => _speedMph * GetMinutes() / 60;

    public override double GetSpeed() => _speedMph;

    public override double GetPace() => 60 / _speedMph;

    protected override string GetActivityName() => "Cycling";
}
