public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _bonusPoints;
    private int _completedCount;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints)
        : this(name, description, points, targetCount, bonusPoints, 0)
    {
    }

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints, int completedCount)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
        _completedCount = completedCount;
    }

    public int TargetCount => _targetCount;
    public int BonusPoints => _bonusPoints;
    public int CompletedCount => _completedCount;
    public override bool IsComplete => _completedCount >= _targetCount;

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        _completedCount++;
        return Points + (IsComplete ? _bonusPoints : 0);
    }

    public override string GetProgress() => $"Completed {_completedCount}/{_targetCount} times";
    public override string GetTypeName() => "Checklist";
}
