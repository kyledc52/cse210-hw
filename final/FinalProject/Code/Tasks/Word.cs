public class Word
{
    private string _word;
    private bool _isUsed = false;
    private Random _random = new Random();
    public Word(string word)
    {
        _word = word;
    }

    public string Scramble()
    {
        char[] letters = _word.ToCharArray();

        for (int i = letters.Length - 1; i > 0; i--) // i is say 5
        {
            int j = _random.Next(i + 1); // j is 4

            // swap letters
            (letters[i], letters[j]) = (letters[j], letters[i]);
        }

        _isUsed = true;
        return new string(letters);
    }

    public string GetWord()
    {
        return _word;
    }

    public bool IsUsed()
    {
        return _isUsed;
    }

    public void SetUsed()
    {
        _isUsed = true;
    }
}