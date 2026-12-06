using System.Linq;
using Godot;
using Godot.Collections;

namespace aoc26godot.Days;

public partial class Day02 : Day
{
    protected override int DayNumber => 2;

    private const string Colors = "roygbvroygbv";

    protected override int Part1(string input)
    {
        var pos = 0;
        var dist = 0;
        foreach (var c in input)
        {
            var targetPos = Colors.Find(c, pos + 1);
            if (targetPos < 0)
            {
                GD.PushError($"Invalid color char '{c}'");
                return -1;
            }

            dist += targetPos - pos;

            pos = targetPos % 6;
        }

        return dist;
    }

    protected override int Part2(string input)
    {
        var pos = 0;
        var dist = 0;
        foreach (var c in input)
        {
            var targetPos = Colors.Find(c, pos + 1);
            if (targetPos < 0)
            {
                GD.PushError($"Invalid color char '{c}'");
                return -1;
            }

            dist += targetPos - pos;

            pos = targetPos % 6;
        }

        return dist;
    }
}