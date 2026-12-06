class Program
{
    static void Main()
    {
        List<Activity> activities =
        [
            new Running(new DateOnly(2022, 11, 3), 30, 3.0),
            new Cycling(new DateOnly(2022, 11, 3), 30, 15.0),
            new Swimming(new DateOnly(2022, 11, 3), 30, 40)
        ];

        Console.WriteLine("EXERCISE TRACKING");
        Console.WriteLine(new string('-', 82));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
