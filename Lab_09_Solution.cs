using System;
using System.Collections.Generic;

// Snow Cinema - Movie Theater Manager (SOLUTION)

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Welcome to Snow Cinema ===");
        Console.WriteLine();

        Console.WriteLine("===== Part 1: Sold on Both Days =====");

        List<string> fridayGenres = new List<string> { "Action", "Comedy", "Action", "Drama" };
        List<string> saturdayGenres = new List<string> { "Comedy", "Horror", "Action" };

        List<int> fridayScreens = new List<int> { 1, 3, 1, 2 };
        List<int> saturdayScreens = new List<int> { 1, 2, 4, 2 };

        HashSet<string> bothGenres = InBoth(fridayGenres, saturdayGenres);
        Console.Write("Genres: ");
        PrintSet(bothGenres);

        HashSet<int> bothScreens = InBoth(fridayScreens, saturdayScreens);
        Console.Write("Screens: ");
        PrintSet(bothScreens);

        Console.WriteLine();
        Console.WriteLine("===== Part 2: Theater Records =====");

        Console.WriteLine("-- Customer ratings --");
        Dictionary<string, List<int>> ratings = new Dictionary<string, List<int>>();
        ratings = AddToGroup(ratings, "Space Race", 5);
        ratings = AddToGroup(ratings, "Ocean Quest", 3);
        ratings = AddToGroup(ratings, "Space Race", 4);
        PrintGroups(ratings);

        Console.WriteLine("-- Seat bookings --");
        Dictionary<(string, string), List<int>> bookings = new Dictionary<(string, string), List<int>>();
        bookings = AddToGroup(bookings, ("Space Race", "4:00 PM"), 12);
        bookings = AddToGroup(bookings, ("Space Race", "7:00 PM"), 5);
        bookings = AddToGroup(bookings, ("Space Race", "4:00 PM"), 13);
        PrintGroups(bookings);

        Console.WriteLine();
        Console.WriteLine("===== Part 3: Counts =====");
        Console.WriteLine("Ratings for Space Race: " + CountInGroup(ratings, "Space Race"));
        Console.WriteLine("Seats at Space Race 7:00 PM: " + CountInGroup(bookings, ("Space Race", "7:00 PM")));
        Console.WriteLine("Seats at Ocean Quest 4:00 PM: " + CountInGroup(bookings, ("Ocean Quest", "4:00 PM")));
    }

    static HashSet<T> InBoth<T>(List<T> first, List<T> second)
    {
        HashSet<T> result = new HashSet<T>(first);   // copy, duplicates removed
        result.IntersectWith(second);                 // keep only items in both
        return result;
    }

    static Dictionary<TKey, List<TValue>> AddToGroup<TKey, TValue>(
        Dictionary<TKey, List<TValue>> groups, TKey key, TValue value)
    {
        if (!groups.ContainsKey(key))
        {
            groups[key] = new List<TValue>();
        }

        groups[key].Add(value);

        return groups;
    }

    static int CountInGroup<TKey, TValue>(Dictionary<TKey, List<TValue>> groups, TKey key)
    {
        if (groups.ContainsKey(key))
        {
            return groups[key].Count;
        }

        return 0;
    }

    static void PrintSet<T>(HashSet<T> set)
    {
        Console.WriteLine("{ " + string.Join(", ", set) + " }");
    }

    static void PrintGroups<TKey, TValue>(Dictionary<TKey, List<TValue>> groups)
    {
        foreach (var (key, list) in groups)
        {
            Console.WriteLine(key + " -> " + string.Join(", ", list));
        }
    }
}
