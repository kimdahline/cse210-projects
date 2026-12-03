public class EternalGoal : Goal
{
    private int _timesRecorded;

    public EternalGoal(string name, string description, int points)
        : this(name, description, points, 0)
    {
    }

    public EternalGoal(string name, string description, int points, int timesRecorded)
        : base(name, description, points)
    {
        _timesRecorded = timesRecorded;
    }

    public int TimesRecorded => _timesRecorded;
    public override bool IsComplete => false;

    public override int RecordEvent()
    {
        _timesRecorded++;
        return Points;
    }

    public override string GetProgress() => $"Recorded {_timesRecorded} time(s)";
    public override string GetTypeName() => "Eternal";
}
