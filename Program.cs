namespace Assignment_12._1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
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
