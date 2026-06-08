namespace heer;

/// <summary>
/// Generates and manages a Word Search grid: places words, fills blanks,
/// and validates player selections.
/// </summary>
public class WordSearchPuzzle
{
    // ── Backing fields (req #2: all non-static fields are private) ──────────
    private int _size;
    private char[,] _grid;
    private string[] _words;
    private readonly HashSet<string> _foundWords = new();
    private readonly Dictionary<string, List<(int r, int c)>> _placements = new();

    // Default word list (video-game characters theme for the arcade showcase)
    private static readonly string[] DefaultWords =
        { "MARIO", "LINK", "YOSHI", "KIRBY", "SONIC", "SAMUS", "CLOUD", "PEACH", "TOAD", "LUIGI" };

    // All 8 movement directions: (row-delta, col-delta)
    private static readonly (int dr, int dc)[] Directions =
    {
        ( 0,  1), ( 0, -1),   // right, left
        ( 1,  0), (-1,  0),   // down, up
        ( 1,  1), ( 1, -1),   // down-right, down-left
        (-1,  1), (-1, -1),   // up-right, up-left
    };

    // ── Full property (req #3) ───────────────────────────────────────────────

    /// <summary>Grid dimension (size × size cells).</summary>
    public int Size
    {
        get => _size;
        private set
        {
            if (value < 5)
                throw new ArgumentOutOfRangeException(nameof(value), "Grid size must be at least 5.");
            _size = value;
        }
    }

    // ── Auto-implemented property (req #3) ───────────────────────────────────

    /// <summary>Read-only view of the word list for this puzzle.</summary>
    public IReadOnlyList<string> Words { get; private set; }

    // ── Constructors (req #4: two constructors in one class) ─────────────────

    /// <summary>Default: 10×10 grid with the built-in video-game word list.</summary>
    public WordSearchPuzzle()
    {
        _size = 10;
        _words = DefaultWords;
        _grid = new char[_size, _size];
        Words = Array.AsReadOnly(_words);
    }

    /// <summary>Parameterized: caller supplies the size and words.</summary>
    public WordSearchPuzzle(int size, string[] words)
    {
        Size = size;          // validation fires through the setter
        _words = words;
        _grid = new char[_size, _size];
        Words = Array.AsReadOnly(_words);
    }

    // ── Public API ──────────────────────────────────────────────────────────

    /// <summary>Returns the letter at the given cell (read-only grid access).</summary>
    public char GetCell(int r, int c) => _grid[r, c];

    /// <summary>True when the player has found every word.</summary>
    public bool IsComplete() => _foundWords.Count == _words.Length;

    /// <summary>Returns the grid cells occupied by a placed word.</summary>
    public List<(int r, int c)> GetWordCells(string word) => _placements[word];

    /// <summary>
    /// Fills the grid: places all words, then fills remaining cells with random letters.
    /// Retries up to 10 times if a word can't be placed (shouldn't happen on a 10×10 grid
    /// with ≤10 short words).
    /// </summary>
    public void Generate()
    {
        _grid = new char[_size, _size];
        _placements.Clear();
        _foundWords.Clear();

        var rng = new Random();

        foreach (string word in _words)
        {
            bool placed = false;
            for (int attempt = 0; attempt < 200 && !placed; attempt++)
                placed = TryPlace(word, rng);

            if (!placed)
                throw new InvalidOperationException($"Could not place word: {word}");
        }

        FillRandom(rng);
    }

    /// <summary>
    /// Validates a player's selection from (r1,c1) to (r2,c2).
    /// Returns true and sets <paramref name="foundWord"/> / <paramref name="cells"/>
    /// when the selection matches a not-yet-found word.
    /// req #5 string method 2: ToUpper() normalises the extracted string for comparison.
    /// </summary>
    public bool CheckSelection(int r1, int c1, int r2, int c2,
                               out string? foundWord, out List<(int, int)>? cells)
    {
        foundWord = null;
        cells = null;

        int dr = Math.Sign(r2 - r1);
        int dc = Math.Sign(c2 - c1);

        // Must travel in a straight line (horizontal, vertical, or diagonal)
        int rowSpan = Math.Abs(r2 - r1);
        int colSpan = Math.Abs(c2 - c1);
        if (rowSpan != 0 && colSpan != 0 && rowSpan != colSpan)
            return false;

        // Collect the letters along the selection
        var selectedCells = new List<(int, int)>();
        int r = r1, c = c1;
        while (true)
        {
            selectedCells.Add((r, c));
            if (r == r2 && c == c2) break;
            r += dr;
            c += dc;
        }

        // req #5 string method 2: ToUpper() — ensures case-insensitive match against the word list
        string selected = new string(selectedCells.Select(p => _grid[p.Item1, p.Item2]).ToArray()).ToUpper();

        // Check forward and reversed against every unfound word
        foreach (string word in _words)
        {
            if (_foundWords.Contains(word)) continue;

            string reversed = new string(word.Reverse().ToArray());
            if (selected == word || selected == reversed)
            {
                _foundWords.Add(word);
                foundWord = word;
                cells = selectedCells;
                return true;
            }
        }

        return false;
    }

    // ── Private helpers ──────────────────────────────────────────────────────

    private bool TryPlace(string word, Random rng)
    {
        var (dr, dc) = Directions[rng.Next(Directions.Length)];
        int r0 = rng.Next(_size);
        int c0 = rng.Next(_size);

        // Check all cells in advance
        var cells = new List<(int r, int c)>();
        int r = r0, c = c0;
        foreach (char ch in word)
        {
            if (r < 0 || r >= _size || c < 0 || c >= _size) return false;
            char existing = _grid[r, c];
            if (existing != '\0' && existing != ch) return false;
            cells.Add((r, c));
            r += dr;
            c += dc;
        }

        // Commit the placement
        for (int i = 0; i < word.Length; i++)
            _grid[cells[i].r, cells[i].c] = word[i];

        _placements[word] = cells;
        return true;
    }

    private void FillRandom(Random rng)
    {
        for (int row = 0; row < _size; row++)
            for (int col = 0; col < _size; col++)
                if (_grid[row, col] == '\0')
                    _grid[row, col] = (char)('A' + rng.Next(26));
    }
}
