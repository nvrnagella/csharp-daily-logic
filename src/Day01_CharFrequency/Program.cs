class Program
{
    static void Main()
    {
        string input = "banana";

        Dictionary<char, int> charCount = new Dictionary<char, int>();

        foreach (char ch in input)
        {
            if (charCount.ContainsKey(ch))
            {
                charCount[ch]++;
            }
            else
            {
                charCount[ch] = 1;
            }
        }
        foreach (var item in charCount)
        {
            Console.WriteLine($"{item.Key} -> {item.Value}");
        }

    }
}