using System;
using System.Collections.Immutable;
using System.Linq;
using Godot.Collections;
using CollectionExtensions = System.Collections.Generic.CollectionExtensions;

namespace aoc26godot;

public partial class Day01 : Day
{
    protected override int DayNumber => 1;

    protected override int Part1(string input)
    {
        var freq = new Dictionary<int, int>();
        var nums = input.Split("\n").Select(int.Parse);
        foreach (var n in nums)
        {
            if (!CollectionExtensions.TryAdd(freq, n, 1))
            {
                freq[n]++;
            }
        }

        var mostFreq3 =
            freq.OrderByDescending(e => e.Value)
                .Take(3)
                .Select(e => e.Key)
                .ToList();

        return mostFreq3[0] * mostFreq3[1] * mostFreq3[2];
    }

    protected override int Part2(string input)
    {
        var freq = new Dictionary<int, int>();
        var nums = input.Split("\n").Select(int.Parse);
        foreach (var n in nums)
        {
            if (!CollectionExtensions.TryAdd(freq, n, 1))
            {
                freq[n]++;
            }
        }

        var leastFreq3 =
            freq.OrderBy(e => e.Value)
                .Take(3)
                .Select(e => e.Key)
                .ToList();

        return leastFreq3[0] * leastFreq3[1] * leastFreq3[2];
    }
}