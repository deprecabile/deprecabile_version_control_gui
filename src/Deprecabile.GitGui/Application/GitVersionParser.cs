using System.Globalization;
using System.Text.RegularExpressions;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Application;

/// <summary>Interpreta l'output di <c>git --version</c>.</summary>
internal static class GitVersionParser
{
    // Dopo i primi due numeri ogni distribuzione aggiunge il proprio suffisso, come .windows.1 o .rc1.
    private static readonly Regex Version = new(@"\Agit version (([0-9]+)\.([0-9]+)(?![0-9])\S*)", RegexOptions.CultureInvariant);

    public static GitVersion? Parse(string output)
    {
        var match = Version.Match(output);
        return match.Success && TryParse(match.Groups[2], out var major) && TryParse(match.Groups[3], out var minor)
            ? new GitVersion(major, minor, match.Groups[1].Value) : null;
    }

    private static bool TryParse(Group digits, out int value) =>
        int.TryParse(digits.ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out value);
}
