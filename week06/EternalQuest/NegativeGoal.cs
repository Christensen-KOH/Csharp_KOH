public class NegativeGoal : Goal
{
    private int _timesSlipped;

    public NegativeGoal(string name, string description, int penalty, int timesSlipped = 0)
        : base(name, description, penalty)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent()
    {
        _timesSlipped++;
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetShortName()} ({GetDescription()}) -- Slipped {_timesSlipped} time(s), -{GetPoints()} each";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{BaseFields()}|{_timesSlipped}";
    }
}
