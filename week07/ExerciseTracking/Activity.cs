using System;

public class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected int GetMinutes()
    {
        return _minutes;
    }

    protected string GetActivityName()
    {
        return GetType().Name;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public virtual string GetSummary()
    {
        string dateText = _date.ToString("dd MMM yyyy");
        double distance = GetDistance();
        double speed = GetSpeed();
        double pace = GetPace();
        return $"{dateText} {GetActivityName()} ({_minutes} min): Distance {distance:0.0} km, Speed {speed:0.0} kph, Pace: {pace:0.0} min per km";
    }
}
