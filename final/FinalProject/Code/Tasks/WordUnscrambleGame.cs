using System.Diagnostics;

// Manages word game
public class WordUnscrableGame
{
    private Dictionary<int, Word> _words = new Dictionary<int, Word>()
    {
        {0, new Word("APPLE")},
        {1, new Word("HOUSE")},
        {2, new Word("TIGER")},
        {3, new Word("BEACH")},
        {4, new Word("MUSIC")},
        {5, new Word("PLANT")},
        {6, new Word("SMILE")},
        {7, new Word("DANCE")}
    };
    private Random _random = new Random();
    private Stopwatch _playAgainCoolDownTimer = new Stopwatch();
    private Stopwatch _gameTimer = new Stopwatch();
    private int _cooldownDuration = 5;
    private int _gameDurationAllowed = 60;
    private int _attemptsPerGame = 3;
    private bool _gameWasPlayed = false;

    // Selects an unused word, scrambles it, and returns both the original and scrambled versions.
    public (string, string) GetScrambleWord()
    {
        // Scramble the word
        string scrambleWord;
        string correctWord;
        while (true) { // didn't get a new word
            int randIndex = _random.Next(0, _words.Count);
            if (!_words[randIndex].IsUsed()) // word isnt used
            {
                scrambleWord = _words[randIndex].Scramble();
                correctWord = _words[randIndex].GetWord();

                _words[randIndex].SetUsed();
                break;
            }
        }

        return (correctWord, scrambleWord);
    }

    // Runs the word unscrambling game and checks whether the player guesses correctly.
    public bool PlayScrambleGame()
    {
        _gameWasPlayed = false;
        if (_playAgainCoolDownTimer.IsRunning)
        {
            if (_playAgainCoolDownTimer.Elapsed.TotalSeconds < _cooldownDuration)
            {
                return false;
            }

            // When timer gets over cooldownduration, then reset
            _playAgainCoolDownTimer.Reset();
        }

        // New game is starting
        _gameTimer.Restart();
        _gameWasPlayed = true;

        (string correctWord, string scrambledWord) = GetScrambleWord();
        int amountOfAttempts = 0;

        Console.WriteLine();
        Console.WriteLine($"You have {_gameDurationAllowed} seconds to unscramble this word! You have {_attemptsPerGame} tries. Go!    ");
        Console.WriteLine($"Unscramble this word: {scrambledWord}.      ");


        // Continues accepting guesses until the player runs out of attempts or time.
        while (amountOfAttempts < _attemptsPerGame && _gameTimer.Elapsed.TotalSeconds < _gameDurationAllowed)
        {
            string guess = GetUserWordGuess();
            amountOfAttempts++;

            if (guess != correctWord)
            {
                Console.WriteLine($"Incorrect. You have {_attemptsPerGame - amountOfAttempts} tries left.");
            }
            else
            {
                _playAgainCoolDownTimer.Restart();
                Console.WriteLine($"Correct!");
                return true;
            }
        }

        // Player lost
        Console.WriteLine($"Failed to guess the word. Try again in {_cooldownDuration} seconds.");
        _playAgainCoolDownTimer.Restart();

        return false;
    }

    // Checks whether a game was started during the most recent call to PlayScrambleGame.
    public bool WasGamePlayed()
    {
        return _gameWasPlayed;
    }

    // Reads the player's guess, removes surrounding whitespace, and converts it to uppercase.
    private string GetUserWordGuess()
    {
        return Console.ReadLine().Trim().ToUpper();
    }
}