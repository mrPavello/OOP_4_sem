using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextCalculator
{
    public class Calculator : ICalculator
    {
        public string ReplaceSubstring(string inputText, string oldText, string newText)
        {
            return inputText.Replace(oldText, newText);
        }

        public string DeleteSubstrings(string inputText, List<string> strings)
        {
            string result = inputText;

            foreach (string substr in strings)
            {
                result = result.Replace(substr, "");
            }
            return result;
        } 

        public char GetSymbolByIndex(string inputText, int index)
        {
            return inputText[index];
        }

        public int GetLength(string inputText)
        {
            return inputText.Length;
        }

        public int GetVowelsCount(string inputText)
        {
            string consonants = "aeiouyаеёиоуыэюя";
            return inputText.ToLower().Count(ch => consonants.Contains(ch));
        }

        public int GetConsentsCount(string inputText)
        {
            string consonants = "bcdfghjklmnpqrstvwxyzабвгджзйклмнпрстфхцчшщъь";
            return inputText.ToLower().Count(ch => consonants.Contains(ch));
        }

        public int GetSentencesCount(string inputText)
        {
            if (string.IsNullOrEmpty(inputText))
            {
                return 0;
            }

            int sentencesCount = 0;
            string punctuations = ".!?";

            for (int i = 0; i < inputText.Length; i++)
            {
                if (punctuations.Contains(inputText[i]))
                {
                    sentencesCount++;
                    while (i + 1 < inputText.Length && punctuations.Contains(inputText[i + 1]))
                    {
                        i++;
                    }
                }
                
            }

            return sentencesCount;
        }

        public int GetWordsCount(string inputText)
        {
            if (string.IsNullOrEmpty(inputText))
            {
                return 0;
            }

            int wordsCount = 0;
            string punctuations = ".!? ";
            for (int i = 0; i < inputText.Length; i++)
            {
                if (!punctuations.Contains(inputText[i]))
                {
                    wordsCount++;
                    while (i + 1 < inputText.Length && !punctuations.Contains(inputText[i + 1]))
                    {
                        i++;
                    }
                }
            }

            return wordsCount;
        }
    }
}
