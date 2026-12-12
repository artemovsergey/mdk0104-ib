namespace Practice08;

public static class ReportBuilder
{
    public static async Task<string> BuildAsync(IEnumerable<string> lines)
    {
        List<string> kept = new();
        foreach (string line in lines)
        {
            await Task.Yield();
            string trimmed = line.Trim();
            if (trimmed.Length > 0)
            {
                kept.Add(trimmed);
            }
        }

        await Task.Yield();
        return string.Join("; ", kept);
    }

    public static async Task<int> CountAsync(IEnumerable<string> lines)
    {
        string report = await BuildAsync(lines);
        return report.Length;
    }
}
