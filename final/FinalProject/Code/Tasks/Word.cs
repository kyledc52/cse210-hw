// Stores a word and tracks whether it has been used in the game.
public class Word
{
    private string _word;
    private bool _isUsed = false;
    private Random _random = new Random();

    // Creates a Word object with the word that will be used in the game.
    public Word(string word)
    {
        _word = word;
    }

    // Randomly rearranges the letters of the word and returns the scrambled version.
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

    // Returns the original, unscrambled word.
    public string GetWord()
    {
        return _word;
    }

    // Checks whether this word has been used.
    public bool IsUsed()
    {
        return _isUsed;
    }

    // Marks this word as used.
    public void SetUsed()
    {
        _isUsed = true;
    }
}