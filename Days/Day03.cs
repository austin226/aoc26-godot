using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Godot;

namespace aoc26godot.Days;

public partial class Day03 : Day
{
    protected override int DayNumber => 3;

    private static List<List<int>> ParseTreePositions(string input)
    {
        var rows = input.Split("\n");
        var h = rows.Length;
        Debug.Assert(h > 0, "empty input");
        var w = rows[0].Length;
        Debug.Assert(h == w, "non-square input");

        List<List<int>> treePositions = [];
        foreach (var row in rows)
        {
            List<int> rowTreePos = [];
            for (var i = 0; i < row.Length; i++)
                if (row[i] == '#')
                    rowTreePos.Add(i);

            treePositions.Add(rowTreePos);
        }

        return treePositions;
    }
    
    private static int CountSquares(List<List<int>> treePositions)
    {
        var squaresCount = 0;
        for (var r = 0; r < treePositions.Count - 1; r++)
        {
            var rowTreePositions = treePositions[r];
            if (rowTreePositions.Count < 2)
                // no squares start in this row
                continue;

            var pairsInRow = from a in rowTreePositions
                from b in rowTreePositions
                where a < b
                select new Tuple<int, int>(a, b);

            foreach (var pair in pairsInRow)
            {
                var (a, b) = pair;
                var width = b - a;
                if (r + width < treePositions.Count
                    && treePositions[r + width].Contains(a)
                    && treePositions[r + width].Contains(b))
                {
                    squaresCount++;
                }
            }
        }

        return squaresCount;
    }

    protected override int Part1(string input)
    {
        var treePositions = ParseTreePositions(input);
        return CountSquares(treePositions);
    }

    protected override int Part2(string input)
    {
        return -1;
    }
}