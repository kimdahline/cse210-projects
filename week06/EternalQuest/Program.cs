using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Program
{
    // Creativity beyond the core requirements: score-based levels, themed titles,
    // milestone achievements, and a level-up announcement reward continued progress.
    private static readonly List<Goal> _goals = new List<Goal>();
    private static int _score;
    private static readonly string SaveFile = Path.Combine(AppContext.BaseDirectory, "eternal-quest-save.json");

    static void Main(string[] args)
    {
        bool keepRunning = true;

        while (keepRunning)
        {
            Console.WriteLine("\n=== Eternal Quest ===");
            Console.WriteLine($"Score: {_score} points | Level {GetLevel()} — {GetLevelTitle()}");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Record a goal event");
            Console.WriteLine("4. Show score and achievements");
            Console.WriteLine("5. Save progress");
            Console.WriteLine("6. Load progress");
            Console.WriteLine("7. Quit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1": CreateGoal(); break;
                case "2": ListGoals(); break;
                case "3": RecordEvent(); break;
                case "4": ShowAchievements(); break;
                case "5": SaveProgress(); break;
                case "6": LoadProgress(); break;
                case "7": keepRunning = false; break;
                default: Console.WriteLine("Please enter a number from 1 to 7."); break;
            }
        }

        Console.WriteLine("Keep going on your Eternal Quest!");
    }

    private static void CreateGoal()
    {
        Console.WriteLine("\nGoal type: 1. Simple  2. Eternal  3. Checklist");
        string type = ReadChoice("Choose a type: ", "1", "2", "3");
        string name = ReadRequiredText("Goal name: ");
        string description = ReadRequiredText("Description: ");
        int points = ReadNonNegativeInt("Points for each completion: ");

        Goal goal;
        if (type == "1")
        {
            goal = new SimpleGoal(name, description, points);
        }
        else if (type == "2")
        {
            goal = new EternalGoal(name, description, points);
        }
        else
        {
            int target = ReadPositiveInt("How many completions are needed? ");
            int bonus = ReadNonNegativeInt("Bonus points on the final completion: ");
            goal = new ChecklistGoal(name, description, points, target, bonus);
        }

        _goals.Add(goal);
        Console.WriteLine($"Added {goal.GetTypeName()} goal: {goal.Name}");
    }

    private static void ListGoals()
    {
        Console.WriteLine("\nYour goals:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Choose option 1 to create one.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Goal goal = _goals[i];
            string completion = goal is EternalGoal ? "[∞]" : goal.IsComplete ? "[X]" : "[ ]";
            Console.WriteLine($"{i + 1}. {completion} {goal.Name} ({goal.GetTypeName()}) — {goal.Description}");
            Console.WriteLine($"   {goal.GetProgress()} | {goal.Points} points per event");
        }
    }

    private static void RecordEvent()
    {
        ListGoals();
        if (_goals.Count == 0)
        {
            return;
        }

        int selection = ReadIntInRange("Enter the goal number to record (0 to cancel): ", 0, _goals.Count);
        if (selection == 0)
        {
            return;
        }

        Goal goal = _goals[selection - 1];
        int earned = goal.RecordEvent();
        if (earned == 0)
        {
            Console.WriteLine("That goal is already complete, so no points were added.");
            return;
        }

        _score += earned;
        Console.WriteLine($"Recorded '{goal.Name}' and earned {earned} points. New score: {_score}.");
        if (goal.IsComplete)
        {
            Console.WriteLine("Goal completed!");
        }

        AnnounceLevelUp();
    }

    private static void SaveProgress()
    {
        SaveData data = new SaveData { Score = _score };
        foreach (Goal goal in _goals)
        {
            GoalData item = new GoalData
            {
                Type = goal.GetTypeName(),
                Name = goal.Name,
                Description = goal.Description,
                Points = goal.Points,
                IsComplete = goal is SimpleGoal simple && simple.IsComplete
            };

            if (goal is EternalGoal eternal)
            {
                item.TimesRecorded = eternal.TimesRecorded;
            }
            else if (goal is ChecklistGoal checklist)
            {
                item.TargetCount = checklist.TargetCount;
                item.BonusPoints = checklist.BonusPoints;
                item.CompletedCount = checklist.CompletedCount;
            }

            data.Goals.Add(item);
        }

        try
        {
            File.WriteAllText(SaveFile, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"Progress saved to {Path.GetFullPath(SaveFile)}");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not save progress: {ex.Message}");
        }
    }

    private static void LoadProgress()
    {
        if (!File.Exists(SaveFile))
        {
            Console.WriteLine($"Save file not found: {Path.GetFullPath(SaveFile)}");
            return;
        }

        try
        {
            SaveData data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(SaveFile));
            if (data == null)
            {
                Console.WriteLine("The save file is empty or invalid.");
                return;
            }

            List<Goal> loadedGoals = new List<Goal>();
            foreach (GoalData item in data.Goals ?? new List<GoalData>())
            {
                Goal goal = item.Type switch
                {
                    "Simple" => new SimpleGoal(item.Name, item.Description, item.Points, item.IsComplete),
                    "Eternal" => new EternalGoal(item.Name, item.Description, item.Points, item.TimesRecorded),
                    "Checklist" => new ChecklistGoal(item.Name, item.Description, item.Points, item.TargetCount, item.BonusPoints, item.CompletedCount),
                    _ => null
                };

                if (goal != null)
                {
                    loadedGoals.Add(goal);
                }
            }

            _goals.Clear();
            _goals.AddRange(loadedGoals);
            _score = data.Score;
            Console.WriteLine($"Loaded {_goals.Count} goal(s). Current score: {_score}.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
        {
            Console.WriteLine($"Could not load progress: {ex.Message}");
        }
    }

    private static void ShowAchievements()
    {
        Console.WriteLine($"\nScore: {_score} points");
        Console.WriteLine($"Level {GetLevel()} — {GetLevelTitle()}");
        int nextLevelScore = GetLevel() * 500;
        if (nextLevelScore > _score)
        {
            Console.WriteLine($"{nextLevelScore - _score} points until the next level.");
        }

        string[] milestones = { "First Steps (250 points)", "Questing Hero (1,000 points)", "Eternal Champion (2,500 points)" };
        int[] thresholds = { 250, 1000, 2500 };
        Console.WriteLine("Achievements:");
        for (int i = 0; i < thresholds.Length; i++)
        {
            Console.WriteLine($"{(_score >= thresholds[i] ? "[X]" : "[ ]")} {milestones[i]}");
        }
    }

    private static int GetLevel() => (_score / 500) + 1;

    private static string GetLevelTitle()
    {
        return GetLevel() switch
        {
            1 => "Beginner",
            2 => "Seeker",
            3 => "Pathfinder",
            4 => "Questing Hero",
            _ => "Eternal Champion"
        };
    }

    private static void AnnounceLevelUp()
    {
        if (_score > 0 && _score % 500 < 1000 && (_score - 1) / 500 < _score / 500)
        {
            Console.WriteLine($"Level up! You are now Level {GetLevel()} — {GetLevelTitle()}!");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Please enter some text.");
        }
    }

    private static string ReadChoice(string prompt, params string[] choices)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine();
            if (choices.Contains(value))
            {
                return value;
            }

            Console.WriteLine("Please choose one of the listed options.");
        }
    }

    private static int ReadNonNegativeInt(string prompt) => ReadIntInRange(prompt, 0, int.MaxValue);
    private static int ReadPositiveInt(string prompt) => ReadIntInRange(prompt, 1, int.MaxValue);

    private static int ReadIntInRange(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Please enter a whole number from {minimum} to {maximum}.");
        }
    }
}
