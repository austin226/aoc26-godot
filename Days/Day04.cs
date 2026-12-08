using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Godot;

namespace aoc26godot.Days;

public partial class Day04 : Day
{
    private readonly List<string> _charset = ["r", "o", "y", "g", "b", "v"];

    protected override int DayNumber => 4;
    // todo bool check instructions on barcode
    // todo precompute all instructions of each len

    private List<string> InstOfLen(int n)
    {
        switch (n)
        {
            case <= 0:
                return [];
            case 1:
                return _charset;
        }

        var heads = InstOfLen(1);
        var tails = InstOfLen(n - 1);

        return
        [
            .. from h in heads from t in tails select h + t
        ];
    }

    private string ShortestInstructions(string barcode)
    {
        var threes = InstOfLen(5);
        // foreach (var three in threes) GD.Print(three);
        return "";
    }

    protected override int Part1(string input)
    {
        var lines = input.Split("\n");

        var total = 0;

        foreach (var line in lines)
        {
            var instr = ShortestInstructions(line);
            // GD.Print($"Instructions for barcode '{line}': '{instr}' ({instr.Length})");
            total += instr.Length;
        }

        return 0;
    }

    protected override int Part2(string input)
    {
        return -1;
    }
}