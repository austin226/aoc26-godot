using System;
using System.Collections.Generic;
using System.Diagnostics;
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

    private static List<List<int>> ParseTreePositions(List<List<char>> mat)
    {
        var h = mat.Count;
        Debug.Assert(h > 0, "empty input");
        var w = mat[0].Count;
        Debug.Assert(h == w, "non-square input");

        List<List<int>> treePositions = [];
        foreach (var row in mat)
        {
            List<int> rowTreePos = [];
            for (var i = 0; i < row.Count; i++)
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

    /// <summary>
    ///     Rotate square matrix clockwise by 1
    /// </summary>
    /// <param name="mat"></param>
    private static void Rotate(List<List<char>> mat)
    {
        var width = mat.Count;
        var nRings = width / 2; // round down
        for (var ring = 0; ring < nRings; ring++)
        {
            // start top left
            var topR = ring;
            var botR = width - ring - 1;
            var leftC = ring;
            var rightC = width - ring - 1;
            
            var origTopLeft = mat[topR][leftC];
            
            // slide left side up
            for (var r = topR; r < botR; r++)
            {
                mat[r][leftC] = mat[r + 1][leftC];
            }
            
            // slide bottom side left
            for (var c = leftC; c < rightC; c++)
            {
                mat[botR][c] = mat[botR][c + 1];
            }
            
            // slide right side down
            for (var r = botR; r > topR; r--)
            {
                mat[r][rightC] = mat[r - 1][rightC];
            }
            
            // slide top side right
            for (var c = rightC; c > leftC; c--)
            {
                mat[topR][c] = mat[topR][c - 1];
            }

            mat[topR][leftC + 1] = origTopLeft;
        }
    }

    private static void PrintMat(List<List<char>> mat)
    {
        var sb = new StringBuilder();
        foreach (var row in mat)
        {
            sb.AppendLine(new string(row.ToArray()));
        }

        var s = sb.ToString();
        GD.Print(s);
    }

    private static List<List<char>> InputToMat(string input)
    {
        var lines = input.Split("\n");
        var width = lines[0].Length;
        Debug.Assert(width == lines.Length, $"non-square input\n${input}");

        List<List<char>> mat = [];
        for (var r = 0; r < width; r++)
        {
            List<char> inRow = [];
            for (var c = 0; c < width; c++) inRow.Add(lines[r][c]);
            mat.Add([.. inRow]);
        }

        return mat;
    }

    protected override int Part1(string input)
    {
        var treePositions = ParseTreePositions(input);
        return CountSquares(treePositions);
    }

    protected override int Part2(string input)
    {
        var mat = InputToMat(input);
        var squareLen = mat.Count;

        var sum = 0;
        for (uint i = 0; i < squareLen - 1; i++)
        {
            GD.Print($"Rotation {i}");
            PrintMat(mat);
            var treePositions = ParseTreePositions(mat);
            var squares = CountSquares(treePositions);
            GD.Print($"{squares} squares\n\n");
            sum += squares;
            
            Rotate(mat);
        }

        return sum;
    }
}