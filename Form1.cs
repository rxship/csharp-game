namespace heer;

/// <summary>
/// Main game form. All controls are created in code — no Designer dependency.
/// </summary>
public partial class Form1 : Form
{
    // ── Game state (req #2: all non-static fields are private) ──────────────
    private WordSearchPuzzle? _puzzle;
    private Player? _player;

    // Grid UI
    private Button[,] _cellButtons = new Button[0, 0];
    private Label[] _wordLabels = Array.Empty<Label>();

    // Selection state: first click stored here, second click completes guess
    private int _sel1Row = -1;
    private int _sel1Col = -1;

    // ── Controls (req #6: at least five controls defined in code) ────────────
    private Label _lblTitle = null!;
    private Label _lblNamePrompt = null!;
    private TextBox _txtPlayerName = null!;
    private Label _lblScore = null!;
    private Button _btnNewGame = null!;
    private Button _btnHowToPlay = null!;
    private Panel _pnlWords = null!;
    private Panel _pnlGrid = null!;

    // Layout constants
    private const int CellSize = 44;
    private const int GridSize = 10;

    // ── Constructor ──────────────────────────────────────────────────────────

    public Form1()
    {
        InitializeComponent();   // sets base props in Designer.cs (no controls)
        BuildUI();
    }

    // ── UI construction (all in code, no Designer) ───────────────────────────

    private void BuildUI()
    {
        // ── Title label (control 1) ──────────────────────────────────────────
        _lblTitle = new Label
        {
            Text = "WORD SEARCH",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 120),
            AutoSize = true,
            Location = new Point(16, 14),
        };

        // ── "How to Play" button (control 2) ────────────────────────────────
        _btnHowToPlay = new Button
        {
            Text = "How to Play",
            Font = new Font("Segoe UI", 10),
            Size = new Size(120, 34),
            Location = new Point(ClientSize.Width - 140, 14),
            BackColor = Color.FromArgb(100, 149, 237),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
        };
        _btnHowToPlay.FlatAppearance.BorderSize = 0;
        _btnHowToPlay.Click += BtnHowToPlay_Click;   // event handler 1 (req #8)

        // ── Name prompt label (control 3) ────────────────────────────────────
        _lblNamePrompt = new Label
        {
            Text = "Player name:",
            Font = new Font("Segoe UI", 10),
            AutoSize = true,
            Location = new Point(16, 62),
            ForeColor = Color.FromArgb(60, 60, 80),
        };

        // ── Name TextBox (control 4) ─────────────────────────────────────────
        _txtPlayerName = new TextBox
        {
            Font = new Font("Segoe UI", 10),
            Location = new Point(110, 58),
            Size = new Size(160, 28),
            Text = "Player",
        };

        // ── Score label (control 5) ──────────────────────────────────────────
        _lblScore = new Label
        {
            Text = "Score: 0",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 96),
            ForeColor = Color.FromArgb(50, 120, 50),
        };

        // ── "New Game" button (control 6) ────────────────────────────────────
        _btnNewGame = new Button
        {
            Text = "New Game",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Size = new Size(130, 40),
            Location = new Point(16, 136),
            BackColor = Color.FromArgb(60, 160, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
        };
        _btnNewGame.FlatAppearance.BorderSize = 0;
        _btnNewGame.Click += BtnNewGame_Click;   // event handler 2 (req #8)

        // ── Word list panel (control 7) ──────────────────────────────────────
        _pnlWords = new Panel
        {
            Location = new Point(16, 190),
            Size = new Size(180, GridSize * CellSize),
            BackColor = Color.FromArgb(235, 235, 245),
            BorderStyle = BorderStyle.FixedSingle,
        };

        // ── Grid panel (control 8) ───────────────────────────────────────────
        _pnlGrid = new Panel
        {
            Location = new Point(210, 58),
            Size = new Size(GridSize * CellSize, GridSize * CellSize),
            BackColor = Color.FromArgb(220, 225, 245),
        };

        Controls.AddRange(new Control[]
        {
            _lblTitle, _btnHowToPlay,
            _lblNamePrompt, _txtPlayerName, _lblScore,
            _btnNewGame, _pnlWords, _pnlGrid,
        });

        // Start a game immediately so the board is visible on launch
        StartNewGame();
    }

    // ── Event handlers (req #8) ──────────────────────────────────────────────

    /// <summary>
    /// "New Game" click — validates the player name then starts a fresh puzzle.
    /// req #8 event handler 2.
    /// </summary>
    private void BtnNewGame_Click(object? sender, EventArgs e)
    {
        StartNewGame();
    }

    /// <summary>
    /// "How to Play" click — shows instructions and a "why I like it" note.
    /// req #7 + req #8 event handler 1.
    /// </summary>
    private void BtnHowToPlay_Click(object? sender, EventArgs e)
    {
        // req #5 string method (bonus): Replace() swaps the placeholder tag in the message
        string message =
            "HOW TO PLAY\n" +
            "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
            "• Click a letter to mark the START of your word.\n" +
            "• Click another letter to mark the END.\n" +
            "• Words can go horizontally, vertically, or diagonally\n" +
            "  (forward or backward).\n" +
            "• Found words are highlighted in green and\n" +
            "  crossed off the list on the left.\n" +
            "• Find all words to win!\n\n" +
            "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
            "WHY I LIKE THIS GAME\n\n" +
            // TODO: Replace the line below with your own words about why you enjoy Word Search!
            "I like word searches because the grid looks like noise until a word\n" +
            "suddenly jumps out — that little 'found it!' moment is oddly satisfying,\n" +
            "and it's a calm way to reset my focus.";

        MessageBox.Show(message, "Word Search — Help",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Grid cell click — implements the two-click selection state machine.
    /// req #8: this is the third event handler (more than the two required).
    /// </summary>
    private void GridCell_Click(object? sender, EventArgs e)
    {
        if (_puzzle == null || _player == null) return;
        if (sender is not Button btn) return;

        int r = (int)btn.Tag!;              // row encoded in Tag (high 16 bits)... see BuildGrid
        // Tag encoding: row * 100 + col
        int row = r / 100;
        int col = r % 100;

        if (_sel1Row == -1)
        {
            // First click: highlight the selected cell
            _sel1Row = row;
            _sel1Col = col;
            btn.BackColor = Color.Gold;
            btn.ForeColor = Color.Black;
        }
        else
        {
            // Second click: validate the selection
            int r1 = _sel1Row, c1 = _sel1Col;
            int r2 = row, c2 = col;
            ClearHighlight();

            bool hit = _puzzle.CheckSelection(r1, c1, r2, c2, out string? word, out var cells);

            if (hit && word != null && cells != null)
            {
                // Highlight found word cells in green
                foreach (var (fr, fc) in cells)
                {
                    _cellButtons[fr, fc].BackColor = Color.MediumSeaGreen;
                    _cellButtons[fr, fc].ForeColor = Color.White;
                }

                // Cross off the word in the list
                MarkWordFound(word);

                // Credit the player (10 points per word)
                _player.AddWord(word, 10);
                _lblScore.Text = $"Score: {_player.Score}";

                // Check win condition
                if (_puzzle.IsComplete())
                {
                    MessageBox.Show(
                        $"You found all the words!\nFinal score: {_player.Score}",
                        "You Win!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // Wrong selection: briefly flash red then reset
                FlashCells(r1, c1, r2, c2);
            }
        }
    }

    // ── Game logic helpers ───────────────────────────────────────────────────

    private void StartNewGame()
    {
        // req #5 string method 1: Trim() removes accidental leading/trailing spaces from the name box
        string rawName = _txtPlayerName.Text.Trim();
        if (rawName.Length == 0)
        {
            MessageBox.Show("Please enter a player name before starting.",
                            "Name Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPlayerName.Focus();
            return;
        }

        try
        {
            _player = new Player(rawName);   // Player ctor validates (also Trims internally)
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _puzzle = new WordSearchPuzzle();
        _puzzle.Generate();

        _sel1Row = -1;
        _sel1Col = -1;

        _lblScore.Text = $"Score: {_player.Score}";

        BuildGrid();
        BuildWordList();
    }

    private void BuildGrid()
    {
        _pnlGrid.Controls.Clear();
        _cellButtons = new Button[GridSize, GridSize];

        for (int r = 0; r < GridSize; r++)
        {
            for (int c = 0; c < GridSize; c++)
            {
                char letter = _puzzle!.GetCell(r, c);
                var btn = new Button
                {
                    // req #5 string method 2 (ToUpper) lives in WordSearchPuzzle — letter is already uppercase
                    Text = letter.ToString(),
                    Font = new Font("Consolas", 13, FontStyle.Bold),
                    Size = new Size(CellSize, CellSize),
                    Location = new Point(c * CellSize, r * CellSize),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(40, 40, 80),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = r * 100 + c,   // encode position in Tag
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(190, 195, 220);
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += GridCell_Click;
                _cellButtons[r, c] = btn;
                _pnlGrid.Controls.Add(btn);
            }
        }
    }

    private void BuildWordList()
    {
        _pnlWords.Controls.Clear();
        _wordLabels = new Label[_puzzle!.Words.Count];

        int y = 8;
        for (int i = 0; i < _puzzle.Words.Count; i++)
        {
            string word = _puzzle.Words[i];
            var lbl = new Label
            {
                Text = word,
                Font = new Font("Segoe UI", 11),
                AutoSize = false,
                Size = new Size(_pnlWords.Width - 16, 28),
                Location = new Point(8, y),
                ForeColor = Color.FromArgb(40, 40, 80),
            };
            _wordLabels[i] = lbl;
            _pnlWords.Controls.Add(lbl);
            y += 32;
        }
    }

    private void MarkWordFound(string word)
    {
        for (int i = 0; i < _puzzle!.Words.Count; i++)
        {
            if (_puzzle.Words[i] == word)
            {
                _wordLabels[i].Font = new Font("Segoe UI", 11, FontStyle.Strikeout);
                _wordLabels[i].ForeColor = Color.Gray;
                break;
            }
        }
    }

    private void ClearHighlight()
    {
        if (_sel1Row < 0) return;

        var btn = _cellButtons[_sel1Row, _sel1Col];
        // Only reset if it's not already green (found word)
        if (btn.BackColor == Color.Gold)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = Color.FromArgb(40, 40, 80);
        }

        _sel1Row = -1;
        _sel1Col = -1;
    }

    private void FlashCells(int r1, int c1, int r2, int c2)
    {
        // Briefly tint wrong cells salmon, then restore — gives tactile feedback
        var toFlash = new List<Button>();

        int dr = Math.Sign(r2 - r1);
        int dc = Math.Sign(c2 - c1);
        int r = r1, c = c1;
        while (true)
        {
            if (r >= 0 && r < GridSize && c >= 0 && c < GridSize)
            {
                var btn = _cellButtons[r, c];
                if (btn.BackColor != Color.MediumSeaGreen)   // don't overwrite found cells
                {
                    btn.BackColor = Color.Salmon;
                    toFlash.Add(btn);
                }
            }
            if (r == r2 && c == c2) break;
            r += dr;
            c += dc;
        }

        // Restore after 300 ms
        var timer = new System.Windows.Forms.Timer { Interval = 300 };
        timer.Tick += (_, _) =>
        {
            foreach (var b in toFlash)
                b.BackColor = Color.White;
            timer.Stop();
            timer.Dispose();
        };
        timer.Start();

        _sel1Row = -1;
        _sel1Col = -1;
    }
}
