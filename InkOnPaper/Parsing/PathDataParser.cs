namespace InkOnPaper.Parsing;

using SkiaSharp;
using System.Globalization;

static class PathDataParser
{
    public static SKPath Parse(string d)
    {
        var path = new SKPath();
        var tokens = d.Split(' ', ',', StringSplitOptions.RemoveEmptyEntries);
        int i = 0;

        while (i < tokens.Length)
        {
            var cmd = tokens[i++];

            switch (cmd)
            {
                case "M":
                    path.MoveTo(ParseFloat(tokens[i++]), ParseFloat(tokens[i++]));
                    break;

                case "L":
                    path.LineTo(ParseFloat(tokens[i++]), ParseFloat(tokens[i++]));
                    break;

                case "Z":
                case "z":
                    path.Close();
                    break;
            }
        }

        return path;
    }

    private static float ParseFloat(string s)
        => float.Parse(s, CultureInfo.InvariantCulture);
}