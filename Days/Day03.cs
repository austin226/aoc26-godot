namespace aoc26godot.Days;

public partial class Day03 : Day
{
    protected override int DayNumber => 3;

    private static bool Check(string[] lines, int r, int c)
    {
        if (r < 0 || r >= lines.Length || c < 0 || c >= lines.Length) return false;

        return lines[r][c] == '#';
    }

    protected override int Part1(string input)
    {
        var total = 0;

        var lines = input.Split("\n");
        var width = lines.Length;
        for (var r = 0; r < width; r++)
        for (var c = 0; c < width; c++)
        {
            if (lines[r][c] != '#') continue;

            for (var dist = 1; dist < width - r && dist < width - c; dist++)
                // find 3 positions dist away, see if all exist and have '#'
                if (Check(lines, r, c + dist)
                    && Check(lines, r + dist, c)
                    && Check(lines, r + dist, c + dist))
                    total++;
        }

        return total;
    }

    protected override int Part2(string input)
    {
        var total = 0;

        var lines = input.Split("\n");
        var width = lines.Length;
        for (var r = 0; r < width; r++)
        for (var c = 0; c < width; c++)
        {
            if (lines[r][c] != '#') continue;

            for (var y = 0; y < width - r; y++)
            for (var x = 1; x < width - c; x++)
                if (!(x == 0 && y == 0) && Check(lines, r + y, c + x)
                                        && Check(lines, r + y + x, c + x - y)
                                        && Check(lines, r + x, c - y))
                    // GD.Print($"Square at [({r},{c}),({r+y},{c+x}),({r+y+x},{c+x-y}),({r+x},{c-y})]. x={x},y={y}");
                    total++;
        }

        return total;
    }
}