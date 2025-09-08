namespace TextAnalysis;

static class TextGeneratorTask
{
    public static string ContinuePhrase(
        Dictionary<string, string> nextWords,
        string phraseBeginning,
        int wordsCount)
    {
        var words = phraseBeginning?
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .ToList() ?? new List<string>();

        if (wordsCount <= 0 || nextWords == null || nextWords.Count == 0)
            return phraseBeginning ?? string.Empty;

        for (int i = 0; i < wordsCount; i++)
        {
            string next = null;

            if (words.Count >= 2 &&
                nextWords.TryGetValue($"{words[^2]} {words[^1]}", out var v2))
            {
                next = v2;
            }
            else if (words.Count >= 1 &&
                     nextWords.TryGetValue(words[^1], out var v1))
            {
                next = v1;
            }
            else
            {
                break;
            }

            words.Add(next);
        }

        return string.Join(' ', words);
    }
}
