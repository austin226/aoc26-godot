using System.Collections.Generic;
using System.Linq;
using Godot;

namespace aoc26godot.Days;

public partial class Day02 : Day
{
    private const int NColors = 6;
    private const string Colors = "roygbv";
    protected override int DayNumber => 2;

    private static int Cost(char start, char end)
    {
        var startPos = Colors.Find(start);
        var endPos = Colors.Find(end);
        if (startPos == -1 || endPos == -1)
        {
            GD.PushError($"Invalid color char '{startPos}' or '{endPos}");
            return -1;
        }

        if (endPos > startPos) return endPos - startPos;

        return NColors + endPos - startPos;
    }

    protected override int Part1(string input)
    {
        var pos = 0;
        var dist = 0;
        foreach (var end in input)
        {
            var cost = Cost(Colors[pos], end);
            dist += cost;
            pos = Colors.Find(end);
        }

        return dist;
    }

    protected override int Part2(string input)
    {
        var freq = new Godot.Collections.Dictionary<char, int>();
        foreach (var c in input.ToCharArray())
            if (!freq.TryAdd(c, 1))
                freq[c]++;

        var dist = 0;
        var start = 'r';
        for (var i = 0; i < input.Length; i++)
        {
            var end =
                freq.Where(e => e.Value > 0)
                    .MaxBy(e => Cost(start, e.Key))
                    .Key;
            freq[end]--;
            var cost = Cost(start, end);
            dist += cost;
            start = end;
        }

        return dist;
    }
}