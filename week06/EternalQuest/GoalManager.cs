public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private const int _pointsPerLevel = 1000;

    private static readonly string[] _titles =
    {
        "Humble Seeker", "Faithful Apprentice", "Diligent Pilgrim", "Valiant Explorer",
        "Steadfast Knight", "Ninja Unicorn", "Eternal Champion"
    };

    public void Start()
    {
        int choice = 0;
        while (choice != 7)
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
            Console.WriteLine("  6. Delete Goal");
            Console.WriteLine("  7. Quit");
            choice = ReadInt("Select a choice from the menu: ", 1, 7);

            switch (choice)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoalDetails(); break;
                case 3: SaveGoals(); break;
                case 4: LoadGoals(); break;
                case 5: RecordEvent(); break;
                case 6: DeleteGoal(); break;
            }
        }
        Console.WriteLine("Farewell, brave questor!");
    }

    private int GetLevel()
    {
        int level = _score / _pointsPerLevel + 1;
        if (level < 1)
        {
            level = 1;
        }
        return level;
    }

    private string GetTitle()
    {
        int index = GetLevel() - 1;
        if (index > _titles.Length - 1)
        {
            index = _titles.Length - 1;
        }
        return _titles[index];
    }

    public void DisplayPlayerInfo()
    {
        int positiveScore = _score;
        if (positiveScore < 0)
        {
            positiveScore = 0;
        }
        int intoLevel = positiveScore % _pointsPerLevel;
        int filled = intoLevel * 20 / _pointsPerLevel;
        string bar = "";
        for (int i = 0; i < 20; i++)
        {
            if (i < filled)
            {
                bar = bar + "#";
            }
            else
            {
                bar = bar + "-";
            }
        }
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()} {GetTitle()}  [{bar}] {intoLevel}/{_pointsPerLevel}");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("  (no goals yet)");
            return;
        }
        ListGoalNames();
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit)");
        int type = ReadInt("Which type of goal would you like to create? ", 1, 4);

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        string pointsPrompt = "What is the amount of points associated with this goal? ";
        if (type == 4)
        {
            pointsPrompt = "How many points lost each slip? ";
        }
        int points = ReadInt(pointsPrompt, 0, 1000000);

        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case 3:
                int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1, 1000000);
                int bonus = ReadInt("What is the bonus for accomplishing it that many times? ", 0, 1000000);
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case 4:
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal first.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int index = ReadInt("Which goal did you accomplish? ", 1, _goals.Count) - 1;

        int levelBefore = GetLevel();
        int gained = _goals[index].RecordEvent();
        _score += gained;

        if (gained > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {gained} points!");
        }
        else if (gained < 0)
        {
            Console.WriteLine($"Ouch! You lost {-gained} points. Tomorrow is a new day!");
        }
        else
        {
            Console.WriteLine("That goal is already complete - no points this time.");
        }

        Console.WriteLine($"You now have {_score} points.");
        if (GetLevel() > levelBefore)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()}: {GetTitle()}! ***");
        }
        else if (GetLevel() < levelBefore)
        {
            Console.WriteLine($"You dropped to Level {GetLevel()}. Keep fighting!");
        }
    }

    public void DeleteGoal()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals to delete.");
            return;
        }
        ListGoalNames();
        int index = ReadInt("Which goal would you like to delete? ", 1, _goals.Count) - 1;
        _goals.RemoveAt(index);
        Console.WriteLine("Goal deleted.");
    }

    public void SaveGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine("Goals saved.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            int score = int.Parse(lines[0]);
            List<Goal> goals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "")
                {
                    continue;
                }
                Goal goal = CreateGoalFromString(lines[i]);
                if (goal == null)
                {
                    Console.WriteLine("That file is not a valid goal file; nothing was changed.");
                    return;
                }
                goals.Add(goal);
            }

            _score = score;
            _goals = goals;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception)
        {
            Console.WriteLine("That file is not a valid goal file; nothing was changed.");
        }
    }

   
   
    private Goal CreateGoalFromString(string line)
    {
        string[] halves = line.Split(":", 2);
        string[] p = halves[1].Split("|");

        switch (halves[0])
        {
            case "SimpleGoal":
                return new SimpleGoal(p[0], p[1], int.Parse(p[2]), bool.Parse(p[3]));
            case "EternalGoal":
                return new EternalGoal(p[0], p[1], int.Parse(p[2]));
            case "ChecklistGoal":
                return new ChecklistGoal(p[0], p[1], int.Parse(p[2]), int.Parse(p[4]), int.Parse(p[3]), int.Parse(p[5]));
            case "NegativeGoal":
                return new NegativeGoal(p[0], p[1], int.Parse(p[2]), int.Parse(p[3]));
            default:
                return null;
        }
    }

    private string ReadText(string prompt)
    {
        string text = "";
        while (text == "")
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                input = "";
            }
            text = input.Replace("|", "/").Trim();
        }
        return text;
    }

    private int ReadInt(string prompt, int min, int max)
    {
        int value = 0;
        bool valid = false;
        while (!valid)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out value) && value >= min && value <= max)
            {
                valid = true;
            }
            else
            {
                Console.WriteLine($"Please enter a number from {min} to {max}.");
            }
        }
        return value;
    }
}
