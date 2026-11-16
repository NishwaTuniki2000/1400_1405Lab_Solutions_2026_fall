// Homework 7: Generic Tools and Club Members (Generics and HashSet) - SOLUTION
//
// Grading guide (100 points + 5 bonus)
//   Part 1
//     PrintList<T>: right format, no extra comma ................ 15
//     ContainsItem<T>: loop + Equals, returns bool .............. 15
//     Combine<T>: returns a NEW list in the right order ......... 15
//   Part 2
//     MakeSet<T>: returns HashSet<T>, prints each duplicate ..... 20
//     PrintSet<T>: label, items, count; works for string and int  10
//     InBoth<T>: copies a, IntersectWith, originals unchanged ... 15
//   Main does every step in both parts (incl. Contains check) ..... 5
//   Program runs, name at the top ................................ 5
//   Bonus: OnlyInFirst<T> with ExceptWith, originals unchanged .. +5
//   Deduct if: lambdas used, or separate int/string versions written.
//   Do not deduct for a different order of items in a HashSet.

class Program
{
    static void Main(string[] args)
    {
        // ===== Part 1: generic lists =====
        Console.WriteLine("--- Part 1: generic lists ---");
        List<int> nums1 = new List<int> { 3, 7, 9 };
        List<int> nums2 = new List<int> { 1, 2 };
        List<string> colors1 = new List<string> { "red", "blue" };
        List<string> colors2 = new List<string> { "green" };

        PrintList(nums1);
        PrintList(colors1);

        Console.WriteLine("nums1 has 7: " + ContainsItem(nums1, 7));
        Console.WriteLine("colors1 has green: " + ContainsItem(colors1, "green"));

        PrintList(Combine(nums1, nums2));
        PrintList(Combine(colors1, colors2));

        // ===== Part 2: generic sets =====
        Console.WriteLine("--- Part 2: generic sets ---");
        List<string> codeList = new List<string> { "Ana", "Ben", "Ana", "Cal" };
        List<string> mathList = new List<string> { "Ben", "Dee", "Cal", "Dee" };
        List<int> idList = new List<int> { 101, 102, 101, 103 };

        HashSet<string> codeClub = MakeSet(codeList);
        HashSet<string> mathClub = MakeSet(mathList);
        HashSet<int> ids = MakeSet(idList);

        PrintSet("Code club:", codeClub);
        PrintSet("Math club:", mathClub);
        PrintSet("Student IDs:", ids);

        Console.WriteLine("Is Dee in the code club? " + codeClub.Contains("Dee"));

        HashSet<string> both = InBoth(codeClub, mathClub);
        PrintSet("In both clubs:", both);
        PrintSet("Code club:", codeClub);

        // Bonus
        HashSet<string> onlyCode = OnlyInFirst(codeClub, mathClub);
        PrintSet("Only in code club:", onlyCode);
    }

    // ===== Part 1 =====
    static void PrintList<T>(List<T> items)
    {
        Console.Write("[");
        for (int i = 0; i < items.Count; i++)
        {
            Console.Write(items[i]);
            if (i < items.Count - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
    }

    static bool ContainsItem<T>(List<T> items, T target)
    {
        foreach (T item in items)
        {
            if (item.Equals(target))
            {
                return true;
            }
        }
        return false;
    }

    static List<T> Combine<T>(List<T> first, List<T> second)
    {
        List<T> result = new List<T>();
        foreach (T item in first)
        {
            result.Add(item);
        }
        foreach (T item in second)
        {
            result.Add(item);
        }
        return result;
    }

    // ===== Part 2 =====
    static HashSet<T> MakeSet<T>(List<T> items)
    {
        HashSet<T> result = new HashSet<T>();
        foreach (T item in items)
        {
            bool added = result.Add(item);
            if (!added)
            {
                Console.WriteLine("Duplicate: " + item);
            }
        }
        return result;
    }

    static void PrintSet<T>(string label, HashSet<T> set)
    {
        Console.Write(label);
        foreach (T item in set)
        {
            Console.Write(" " + item);
        }
        Console.WriteLine(" (" + set.Count + ")");
    }

    static HashSet<T> InBoth<T>(HashSet<T> a, HashSet<T> b)
    {
        HashSet<T> result = new HashSet<T>(a);
        result.IntersectWith(b);
        return result;
    }

    // Bonus
    static HashSet<T> OnlyInFirst<T>(HashSet<T> a, HashSet<T> b)
    {
        HashSet<T> result = new HashSet<T>(a);
        result.ExceptWith(b);
        return result;
    }
}
