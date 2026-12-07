#nullable enable

namespace UlduzToplama;

public partial class GameForm
{
    private System.ComponentModel.IContainer? components;
    private Panel headerPanel = null!;
    private Panel fieldPanel = null!;
    private Button startButton = null!;
    private Button starButton = null!;
    private Label scoreLabel = null!;
    private Label timeLabel = null!;
    private System.Windows.Forms.Timer countdownTimer = null!;
    private System.Windows.Forms.Timer movementTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerPanel = new Panel();
        fieldPanel = new Panel();
        startButton = new Button();
        starButton = new Button();
        scoreLabel = new Label();
        timeLabel = new Label();
        countdownTimer = new System.Windows.Forms.Timer(components);
        movementTimer = new System.Windows.Forms.Timer(components);
        headerPanel.SuspendLayout();
        fieldPanel.SuspendLayout();
        SuspendLayout();

        startButton.Location = new Point(14, 11);
        startButton.Size = new Size(130, 42);
        startButton.Text = "Başla";
        startButton.Font = new Font("Segoe UI", 12F);
        startButton.UseVisualStyleBackColor = true;
        startButton.Click += StartButton_Click;

        scoreLabel.AutoSize = true;
        scoreLabel.Location = new Point(177, 17);
        scoreLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        scoreLabel.Text = "Xal: 0";

        timeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        timeLabel.Location = new Point(554, 17);
        timeLabel.Size = new Size(120, 32);
        timeLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        timeLabel.Text = "Vaxt: 30";

        headerPanel.BorderStyle = BorderStyle.FixedSingle;
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Size = new Size(720, 66);
        headerPanel.Controls.Add(startButton);
        headerPanel.Controls.Add(scoreLabel);
        headerPanel.Controls.Add(timeLabel);

        starButton.Location = new Point(380, 150);
        starButton.Size = new Size(66, 66);
        starButton.Font = new Font("Segoe UI Symbol", 24F);
        starButton.ForeColor = Color.FromArgb(205, 137, 0);
        starButton.Text = "★";
        starButton.AccessibleName = "Ulduz";
        starButton.AccessibleRole = AccessibleRole.PushButton;
        starButton.TabStop = false;
        starButton.UseVisualStyleBackColor = true;
        starButton.Visible = false;
        starButton.Click += StarButton_Click;

        fieldPanel.Dock = DockStyle.Fill;
        fieldPanel.Controls.Add(starButton);
        fieldPanel.Resize += FieldPanel_Resize;

        countdownTimer.Interval = 50;
        countdownTimer.Tick += CountdownTimer_Tick;
        movementTimer.Interval = 800;
        movementTimer.Tick += MovementTimer_Tick;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 538);
        MinimumSize = new Size(450, 330);
        Controls.Add(fieldPanel);
        Controls.Add(headerPanel);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ulduz toplama";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        fieldPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
