using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextCalculator
{
    internal interface ICalculator
    {
        string ReplaceSubstring(string inputText, string oldText, string newText);
        string DeleteSubstrings(string inputText, List<string> strings);
        char GetSymbolByIndex(string inputText, int index);
        int GetLength(string inputText);
        int GetVowelsCount(string inputText);
        int GetConsentsCount(string inputText);
        int GetSentencesCount(string inputText);
        int GetWordsCount(string inputText);
    }
}
