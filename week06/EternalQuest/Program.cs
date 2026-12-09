// I added:
//  1. Levels: every 1000 points is a new level with a title
//     (Humble Seeker, Ninja Unicorn, Eternal Champion, etc.). There is a
//     progress bar and a LEVEL UP message. If you lose points you can drop a level.
//  2. Negative goals: a fourth kind of goal for bad habits. Each time you
//     record one it takes points away and counts how many times you slipped.
//  3. A menu option to delete a goal.
//  4. Input checking: numbers must be in range, and a bad save file will not
//     erase your current goals.
//  The save file also keeps each goal's progress (checklist counts,
//  completed simple goals, and slip counts).

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Eternal Quest ===");
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
