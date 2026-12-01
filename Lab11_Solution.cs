// Lab 11: School Fair Prize Wheel  (INSTRUCTOR SOLUTION)
// Topics: Random and text files

string[] prizes = { "Free Pizza Slice", "Sticker Pack", "Water Bottle", "Snow College T-Shirt", "Try Again" };
Random rand = new Random();
string path = "winners.txt";

Console.WriteLine("=== School Fair Prize Wheel ===");

// TODO 5
Console.Write("Enter a name (or press Enter to stop): ");
string name = Console.ReadLine();

while (name != "")
{
    string prize = SpinWheel(prizes, rand);

    Console.WriteLine(name + " got: " + prize);
    SaveWinner(path, name, prize);

    Console.WriteLine();
    Console.Write("Enter a name (or press Enter to stop): ");
    name = Console.ReadLine();
}

ShowWinners(path);

// TODO 5 (continued)
Console.WriteLine();
Console.WriteLine("=== Prize Report ===");
foreach (string p in prizes)
{
    Console.WriteLine(p + ": " + CountPrize(path, p));
}


// ---------------- Methods ----------------

// TODO 2
static void SaveWinner(string path, string name, string prize)
{
    File.AppendAllText(path, name + " - " + prize + "\n");
}

// TODO 1
static string SpinWheel(string[] prizes, Random rand)
{
    int index = rand.Next(prizes.Length);   // 0 up to prizes.Length - 1
    return prizes[index];
}

// TODO 3
static void ShowWinners(string path)
{
    Console.WriteLine();
    Console.WriteLine("=== All Winners ===");

    if (File.Exists(path))
    {
        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }
        Console.WriteLine("Total spins: " + lines.Length);
    }
    else
    {
        Console.WriteLine("No winners yet.");
    }
}

// TODO 4
static int CountPrize(string path, string prize)
{
    int count = 0;

    if (File.Exists(path))
    {
        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            if (line.EndsWith(prize))
            {
                count++;
            }
        }
    }

    return count;
}
