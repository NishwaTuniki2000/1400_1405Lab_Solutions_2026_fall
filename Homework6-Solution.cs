// Homework 6: Grade Book (Lists and Lambdas) - SOLUTION
//
// Grading guide (100 points)
//   Part 1 (loops, no lambdas)
//     PrintScores: label and all scores on one line ............ 8
//     GetAverage: loop, returns double rounded to 2 places ...... 12
//     GetPassing: returns a NEW list, original unchanged ........ 12
//     RemoveBelow: loops backwards, returns count removed ....... 16
//   Part 2 (one lambda each, no loops)
//     1. Find  2. FindAll  3. Exists  4. Sort high to low
//     5. ForEach  6. RemoveAll ............................ 8 each = 48
//   Program runs, name at the top ................................ 4

class Program
{
    static void Main(string[] args)
    {
        List<int> scores = new List<int> { 88, 92, 45, 76, 59, 100 };
        PrintScores("Scores:", scores);

        // ===== Part 1: loops =====
        Console.WriteLine("--- Part 1: loops ---");
        Console.WriteLine("Average: " + GetAverage(scores));

        List<int> passing = GetPassing(scores, 60);
        PrintScores("Passing (60+):", passing);

        List<int> copy = new List<int>(scores);
        int removed = RemoveBelow(copy, 60);
        Console.WriteLine("Removed " + removed + " scores below 60");
        PrintScores("Copy now:", copy);

        // ===== Part 2: lambdas =====
        Console.WriteLine("--- Part 2: lambdas ---");

        // 1. Find
        int firstLow = scores.Find(s => s < 60);
        Console.WriteLine("First below 60: " + firstLow);

        // 2. FindAll
        List<int> high = scores.FindAll(s => s >= 90);
        PrintScores("90 or higher:", high);

        // 3. Exists
        bool perfect = scores.Exists(s => s == 100);
        Console.WriteLine("Any perfect score: " + perfect);

        // 4. Sort with a comparison
        List<int> highToLow = new List<int>(scores);
        highToLow.Sort((a, b) => b.CompareTo(a));
        PrintScores("High to low:", highToLow);

        // 5. ForEach
        Console.Write("Curved (+5):");
        scores.ForEach(s => Console.Write(" " + (s + 5)));
        Console.WriteLine();

        // 6. RemoveAll
        int count = scores.RemoveAll(s => s < 60);
        Console.WriteLine("RemoveAll removed: " + count);
        PrintScores("Scores now:", scores);
    }

    static void PrintScores(string label, List<int> scores)
    {
        Console.Write(label);
        foreach (int score in scores)
        {
            Console.Write(" " + score);
        }
        Console.WriteLine();
    }

    static double GetAverage(List<int> scores)
    {
        int sum = 0;
        foreach (int score in scores)
        {
            sum += score;
        }
        double average = (double)sum / scores.Count;
        return Math.Round(average, 2);
    }

    static List<int> GetPassing(List<int> scores, int minScore)
    {
        List<int> result = new List<int>();
        foreach (int score in scores)
        {
            if (score >= minScore)
            {
                result.Add(score);
            }
        }
        return result;
    }

    static int RemoveBelow(List<int> scores, int minScore)
    {
        int count = 0;
        for (int i = scores.Count - 1; i >= 0; i--)
        {
            if (scores[i] < minScore)
            {
                scores.RemoveAt(i);
                count++;
            }
        }
        return count;
    }
}
