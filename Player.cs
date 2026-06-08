namespace heer;

/// <summary>
/// Tracks the current player's name, score, and the words they have found.
/// </summary>
public class Player
{
    // ── Backing fields (req #2: all non-static fields are private) ──────────
    private string _name;
    private int _score;

    // ── Full property with validation (req #3) ───────────────────────────────

    /// <summary>Player display name. Cannot be empty or whitespace-only.</summary>
    public string Name
    {
        get => _name;
        set
        {
            // req #5 string method 1: Trim() strips leading/trailing whitespace
            string trimmed = value.Trim();
            if (trimmed.Length == 0)
                throw new ArgumentException("Player name cannot be empty.");
            _name = trimmed;
        }
    }

    /// <summary>Running score. Cannot go below zero.</summary>
    public int Score
    {
        get => _score;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Score cannot be negative.");
            _score = value;
        }
    }

    // ── Auto-implemented property (req #3) ───────────────────────────────────

    /// <summary>List of words this player has successfully found.</summary>
    public List<string> FoundWords { get; } = new List<string>();

    // ── Constructors (req #4: two constructors in one class) ─────────────────

    /// <summary>Default constructor — player is named "Player" with score 0.</summary>
    public Player()
    {
        _name = "Player";
        _score = 0;
    }

    /// <summary>Parameterized constructor — runs Name validation through the setter.</summary>
    public Player(string name)
    {
        _name = string.Empty; // satisfy the compiler before calling the setter
        Name = name;          // validation fires here
        _score = 0;
    }

    // ── Public methods ───────────────────────────────────────────────────────

    /// <summary>Records a found word and adds points to the score.</summary>
    public void AddWord(string word, int points)
    {
        FoundWords.Add(word);
        Score += points;
    }

    /// <summary>
    /// Returns true when the player has found every word in the supplied collection.
    /// req #5 string method (bonus): Contains() checks membership.
    /// </summary>
    public bool HasFoundAll(IEnumerable<string> words)
    {
        foreach (string w in words)
        {
            // req #5 bonus: Contains() — checks whether FoundWords includes this word
            if (!FoundWords.Contains(w))
                return false;
        }
        return true;
    }
}
