using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Godot;

namespace aoc26godot.Days;

public partial class Day03 : Day
{
    protected override int DayNumber => 3;

    protected override int Part1(string input)
    {
        var total = 0;

        var lines = input.Split("\n");
        var width = lines.Length;
        for (var r = 0; r < width; r++)
        {
            for (var c = 0; c < width; c++)
            {
                if (lines[r][c] != '#') continue;
                
                for (var dist = 1; dist < width - r && dist < width - c; dist++)
                {
                    // find 3 positions dist away, see if all exist and have '#'
                    if (lines[r][c + dist] == '#'
                        && lines[r + dist][c] == '#'
                        && lines[r + dist][c + dist] == '#')
                    {
                        total++;
                    }
                }
            }
        }

        return total;
    }

    protected override int Part2(string input)
    {
        var total = 0;

        var lines = input.Split("\n");
        var width = lines.Length;
        for (var r = 0; r < width; r++)
        {
            for (var c = 0; c < width; c++)
            {
                if (lines[r][c] != '#') continue;
                
                for (var dist = 1; dist < width - r && dist < width - c; dist++)
                {
                    // find 3 positions dist away, see if all exist and have '#'
                    if (lines[r][c + dist] == '#'
                        && lines[r + dist][c] == '#'
                        && lines[r + dist][c + dist] == '#')
                    {
                        total++;
                    }
                }
            }
        }

        return total;
    }
}