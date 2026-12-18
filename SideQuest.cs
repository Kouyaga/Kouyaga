using System;
using System.Collections.Generic;

string[] pickups = args.Length == 0 ? ["42", "42"] : args;
var seen = new HashSet<int>();

foreach (var pickup in pickups)
{
    if (!int.TryParse(pickup, out int id) || id < 1)
    {
        Console.Error.WriteLine("Use positive integers for crystal IDs.");
        return 1;
    }

    bool firstPickup = seen.Add(id);
    Console.WriteLine($"#{id}  {(firstPickup ? "+1" : "already collected")}");
}

Console.WriteLine($"score = {seen.Count}");
return 0;
