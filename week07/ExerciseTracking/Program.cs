using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running run = new Running("03 Dec 2026", 30, 4.8);
        Cycling bike = new Cycling("05 Dec 2026", 45, 22.0);
        Swimming swim = new Swimming("07 Dec 2026", 40, 32);

        activities.Add(run);
        activities.Add(bike);
        activities.Add(swim);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
