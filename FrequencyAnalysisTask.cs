using System.Text;
namespace TextAnalysis;

static class FrequencyAnalysisTask
{
    public static Dictionary<string, string> GetMostFrequentNextWords(List<List<string>> text)
    {
        var bigram = FrequencyAnalysisTask.MakeBigramCountFreq(text);
        var trigram = FrequencyAnalysisTask.MakeTrigramCountFreq(text);
        var result = FrequencyAnalysisTask.NgramModelBuild(bigram);
        var trigramModel = FrequencyAnalysisTask.NgramModelBuild(trigram);
        foreach (var pair in trigramModel)
        {
            result[pair.Key] = pair.Value;
        }
        return result;
    }
    public static Dictionary<string, Dictionary<string, int>> MakeNgramCountFreq(string key, string value, Dictionary<string, Dictionary<string, int>> ngramCountFreq)
    {
        if (!ngramCountFreq.ContainsKey(key))
        {
            int count = 1;
            Dictionary<string, int> inner = new Dictionary<string, int>() { { value, count } };
            ngramCountFreq[key] = inner;
        }
        else
        {
            var innerDict = ngramCountFreq[key];
            if (innerDict.ContainsKey(value))
            {
                ngramCountFreq[key][value]++;
            }
            else
            {
                int count = 1;
                ngramCountFreq[key].Add(value, count);
            }
        }
        return ngramCountFreq;
    }
    public static Dictionary<string, Dictionary<string, int>> MakeBigramCountFreq(List<List<string>> testList)
    {
        Dictionary<string, Dictionary<string, int>> bigramCountFreq = new Dictionary<string, Dictionary<string, int>>();
        foreach (var wordsTest in testList)
        {
            if (wordsTest.Count < 2) continue;
            for (int i = 0; i < wordsTest.Count - 1; i++)
            {
                string key = wordsTest[i];
                string value = wordsTest[i + 1];
                FrequencyAnalysisTask.MakeNgramCountFreq(key, value, bigramCountFreq);
            }
        }
        return bigramCountFreq;
    }
    public static Dictionary<string, Dictionary<string, int>> MakeTrigramCountFreq(List<List<string>> testList)
    {
        Dictionary<string, Dictionary<string, int>> trigramCountFreq = new Dictionary<string, Dictionary<string, int>>();
        foreach (var stringTest in testList)
        {
            if (stringTest.Count < 3) continue;
            for (int i = 0; i < stringTest.Count - 2; i++)
            {
                StringBuilder toKey = new StringBuilder();
                toKey.Append(stringTest[i]);
                toKey.Append(" ");
                toKey.Append(stringTest[i + 1]);
                string key = toKey.ToString();
                string value = stringTest[i + 2];
                FrequencyAnalysisTask.MakeNgramCountFreq(key, value, trigramCountFreq);
            }
        }
        return trigramCountFreq;
    }

    public static Dictionary<string, string> NgramModelBuild(Dictionary<string, Dictionary<string, int>> ngramCountFreq)
    {
        Dictionary<string, string> nGramm = new Dictionary<string, string>();
        foreach (var pair in ngramCountFreq)
        {
            string keyToModel = pair.Key;
            Dictionary<string, int> innerDict = ngramCountFreq[keyToModel];
            int[] countValues = innerDict.Values.ToArray();
            int maxCount = countValues.Max();
            string valueToModel = innerDict.Where(p => p.Value == maxCount)
                                         .Select(p => p.Key)
                                         .OrderBy(v => v, StringComparer.Ordinal)
                                         .First();
            nGramm[keyToModel] = valueToModel;
        }
        return nGramm;
    }
}

