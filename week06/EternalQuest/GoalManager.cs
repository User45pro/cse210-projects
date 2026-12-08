using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();
            if (choice == null)
            {
                break;
            }

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice != "6")
            {
                Console.WriteLine("Please enter a number from 1 to 6.");
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel(_score);
        string rankTitle = GetRankTitle(level);
        Console.WriteLine($"You have {_score} points. (Level {level} - {rankTitle})");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created or loaded yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (lose points for bad habits)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine();

        if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3" && typeChoice != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");

        string pointPrompt = "What is the amount of points associated with this goal? ";
        if (typeChoice == "4")
        {
            pointPrompt = "How many points should be deducted when this happens? ";
        }
        int points = ReadInt(pointPrompt, 1);

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1);
            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ", 0);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (typeChoice == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record yet.");
            return;
        }

        ListGoalNames();
        int selection = ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        int previousLevel = GetLevel(_score);

        int delta = _goals[selection - 1].RecordEvent();
        _score += delta;

        if (delta > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {delta} points!");
        }
        else if (delta < 0)
        {
            Console.WriteLine($"You lost {-delta} points. Keep pushing forward!");
        }

        int newLevel = GetLevel(_score);
        if (newLevel > previousLevel)
        {
            Console.WriteLine($"Level Up! You reached Level {newLevel}: {GetRankTitle(newLevel)}!");
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        if (string.IsNullOrEmpty(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        if (string.IsNullOrEmpty(filename) || !File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            int colonIndex = line.IndexOf(':');
            if (colonIndex < 0)
            {
                continue;
            }

            string type = line.Substring(0, colonIndex);
            string[] parts = line.Substring(colonIndex + 1).Split('|');

            if (type == "SimpleGoal" && parts.Length >= 4)
            {
                _goals.Add(new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])));
            }
            else if (type == "EternalGoal" && parts.Length >= 3)
            {
                _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
            }
            else if (type == "ChecklistGoal" && parts.Length >= 6)
            {
                _goals.Add(new ChecklistGoal(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    int.Parse(parts[4]),
                    int.Parse(parts[3]),
                    int.Parse(parts[5])
                ));
            }
            else if (type == "NegativeGoal" && parts.Length >= 4)
            {
                _goals.Add(new NegativeGoal(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3])));
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goals from {filename}.");
    }

    private int GetLevel(int score)
    {
        if (score < 0)
        {
            return 1;
        }
        return (score / 500) + 1;
    }

    private string GetRankTitle(int level)
    {
        if (level == 1) return "Novice Seeker";
        if (level == 2) return "Steadfast Pilgrim";
        if (level == 3) return "Faithful Builder";
        if (level == 4) return "Disciple Guardian";
        return "Eternal Champion";
    }

    private int ReadInt(string prompt, int minValue, int maxValue = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int number) && number >= minValue && number <= maxValue)
            {
                return number;
            }
            Console.WriteLine($"Please enter a valid whole number between {minValue} and {maxValue}.");
        }
    }

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        if (input == null)
        {
            return "";
        }
        return input.Trim();
    }
}
