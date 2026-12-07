using System.Diagnostics;

namespace UlduzToplama;

public partial class GameForm : Form
{
    private const int GameSeconds = 30;
    private readonly Stopwatch clock = new();
    private int score;

    public GameForm()
    {
        InitializeComponent();
    }

    private void StartButton_Click(object? sender, EventArgs e)
    {
        score = 0;
        scoreLabel.Text = "Xal: 0";
        timeLabel.Text = $"Vaxt: {GameSeconds}";
        startButton.Enabled = false;
        MoveStar();
        starButton.Show();
        clock.Restart();
        countdownTimer.Start();
        movementTimer.Start();
    }

    private void CountdownTimer_Tick(object? sender, EventArgs e)
    {
        UpdateTime();
    }

    private void MovementTimer_Tick(object? sender, EventArgs e)
    {
        if (UpdateTime())
            MoveStar();
    }

    private void StarButton_Click(object? sender, EventArgs e)
    {
        if (!UpdateTime())
            return;

        score++;
        scoreLabel.Text = $"Xal: {score}";
        MoveStar();
        movementTimer.Stop();
        movementTimer.Start();
    }

    private bool UpdateTime()
    {
        if (!clock.IsRunning)
            return false;

        int remaining = Math.Max(0, (int)Math.Ceiling(GameSeconds - clock.Elapsed.TotalSeconds));
        string timeText = $"Vaxt: {remaining}";
        if (timeLabel.Text != timeText)
            timeLabel.Text = timeText;

        if (remaining > 0)
            return true;

        clock.Stop();
        countdownTimer.Stop();
        movementTimer.Stop();
        starButton.Hide();
        MessageBox.Show(this, $"Yekun xal: {score}", "Oyun bitdi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        startButton.Enabled = true;
        return false;
    }

    private void MoveStar()
    {
        int maxX = Math.Max(0, fieldPanel.ClientSize.Width - starButton.Width);
        int maxY = Math.Max(0, fieldPanel.ClientSize.Height - starButton.Height);
        Point next;

        do
        {
            next = new Point(Random.Shared.Next(maxX + 1), Random.Shared.Next(maxY + 1));
        }
        while ((maxX > 0 || maxY > 0) && next == starButton.Location);

        starButton.Location = next;
    }

    private void FieldPanel_Resize(object? sender, EventArgs e)
    {
        starButton.Left = Math.Min(starButton.Left, Math.Max(0, fieldPanel.ClientSize.Width - starButton.Width));
        starButton.Top = Math.Min(starButton.Top, Math.Max(0, fieldPanel.ClientSize.Height - starButton.Height));
    }
}
