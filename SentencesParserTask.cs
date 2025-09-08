using System.Text;
namespace TextAnalysis;

static class SentencesParserTask
{
    public static List<List<string>> ParseSentences(string text)
    {
        var sentencesList = new List<List<string>>();
        string[] lineSeparators = { ".", "!", "?", ";", ":", "(", ")" };
        string[] sepLines = text.Split(lineSeparators, StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in sepLines)
        {
            var sepWords = SentencesParserTask.LineParse(line);
            if (sepWords.Count > 0)
            {
                sentencesList.Add(sepWords);
            }
        }
        return sentencesList;
    }

    public static List<string> LineParse(string line)
    {
        List<string> wordsList = new List<string>();
        StringBuilder w = new StringBuilder();
        foreach (var ch in line)
        {
            if (char.IsLetter(ch) || ch == '\'')
            {
                w.Append(ch);
            }
            else
            {
                if (w.Length > 0)
                {
                    wordsList.Add(w.ToString().ToLower());
                    w.Clear();
                }
            }
        }
        if (w.Length > 0)
        {
            wordsList.Add(w.ToString().ToLower());
        }
        return wordsList;
    }
}