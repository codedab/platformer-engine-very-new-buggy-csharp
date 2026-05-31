using Microsoft.Xna.Framework;

namespace PlatformerEngine;

/// <summary>
/// Loads level tile data from plain-text level files into MonoGame Rectangle objects.
/// BUG 3: Does not skip comment lines — throws FormatException on '#' lines.
/// </summary>
public class LevelLoader
{
    /// <summary>
    /// Reads a level file and returns a list of solid tile rectangles.
    /// BUG 3: '#' comment lines are not skipped, causing a FormatException crash.
    /// </summary>
    public static List<Rectangle> LoadTiles(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Level file not found: {filePath}");

        var tiles = new List<Rectangle>();

        foreach (var rawLine in File.ReadAllLines(filePath))
        {
            var line = rawLine.Trim();

            // Skip blank lines
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // BUG 3: missing comment check — '#' lines reach int.Parse and throw FormatException
            var parts = line.Split(',');
            if (parts.Length < 4)
                throw new FormatException(
                    $"Invalid tile line (expected x,y,width,height): '{line}'");

            int x      = int.Parse(parts[0].Trim());
            int y      = int.Parse(parts[1].Trim());
            int width  = int.Parse(parts[2].Trim());
            int height = int.Parse(parts[3].Trim());

            tiles.Add(new Rectangle(x, y, width, height));
        }

        return tiles;
    }
}
