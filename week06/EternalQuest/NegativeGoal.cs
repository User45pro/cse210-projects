using System;

public class NegativeGoal : Goal
{
    private int _timesTriggered;

    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _timesTriggered = 0;
    }

    public NegativeGoal(string name, string description, int points, int timesTriggered)
        : base(name, description, points)
    {
        _timesTriggered = timesTriggered;
    }

    public override int RecordEvent()
    {
        _timesTriggered++;
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        string unit = "times";
        if (_timesTriggered == 1)
        {
            unit = "time";
        }
        return $"[-] {GetShortName()} ({GetDescription()}) -- Penalty: -{GetPoints()} pts (recorded {_timesTriggered} {unit})";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}|{_timesTriggered}";
    }
}
