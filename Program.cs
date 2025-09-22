namespace Assignment_12._1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<(string note, string magazine)> testCases = new()
            {
                ("a", "b"),
                ("aa", "ab"),
                ("aa", "aab")
            };

            foreach (var testCase in testCases)
            {
                Console.WriteLine(IsRansomNoteable(testCase.note, testCase.magazine));
            }
        }

        static bool IsRansomNoteable(string ransomNote, string magazine)
        {
            Dictionary<char, int> letters = new();
            foreach (var letter in ransomNote)
            {
                if (letters.ContainsKey(letter))
                    letters[letter]++;
                else
                    letters.Add(letter, 1);
            }
            foreach (var letter in magazine)
            {
                if (letters.ContainsKey(letter))
                {
                    letters[letter]--;
                    if (letters[letter] == 0)
                        letters.Remove(letter);
                }
            }
            return letters.Count == 0;
        }
    }
}
