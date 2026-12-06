using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipes;
using System.Linq;
using System.Text;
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
                    squaresCount++;
            }
        }

        return squaresCount;
    }

    private static string RotateSquareInput(string input, uint amount)
    {
        var lines = input.Split("\n");
        var width = lines[0].Length;
        Debug.Assert(width == lines.Length, $"non-square input\n${input}");
        Debug.Assert(amount < width, "amount >= width");

        List<List<char>> inChars = [];
        List<List<char>> outChars = [];
        for (var r = 0; r < width; r++)
        {
            List<char> inRow = [];
            List<char> outRow = [];
            for (var c = 0; c < width; c++)
            {
                inRow.Add(lines[r][c]);
                outRow.Add('?');
            }
            inChars.Add(inRow);
            outChars.Add(outRow);
        }
        
        // TODO finish rotate, use something like https://www.geeksforgeeks.org/dsa/rotate-matrix-elements/

        var sb = new StringBuilder();
        foreach (var row in outChars)
        {
            foreach (var ch in row)
            {
                sb.Append(ch);
            }

            sb.Append('\n');
        }
        return sb.ToString();
    }

    protected override int Part1(string input)
    {
        var treePositions = ParseTreePositions(input);
        return CountSquares(treePositions);
    }

    protected override int Part2(string input)
    {
        var squareLen = input.IndexOf($"\n", StringComparison.Ordinal);
        
        var sum = 0;
        for (uint i = 0; i < squareLen; i++)
        {
            var rotatedInput = RotateSquareInput(input, i);
            GD.Print(rotatedInput);
            sum += CountSquares(ParseTreePositions(rotatedInput));
        }

        return sum;
    }
}