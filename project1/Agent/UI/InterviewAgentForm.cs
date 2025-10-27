using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using project1.Agent.Solvers;
using project1.Agent.Speech;

namespace project1.Agent.UI
{
    internal sealed class InterviewAgentForm : Form
    {
        private readonly SpeechListener _speechListener;
        private readonly CodingAssistant _assistant;
        private readonly Label _statusLabel;
        private readonly RichTextBox _transcriptBox;
        private readonly TextBox _promptInput;
        private readonly Button _solveButton;

        private const int MarginSize = 12;
        private const string Placeholder = "Summarise the question here and press Solve (Ctrl+Enter)";

        public InterviewAgentForm(SpeechListener speechListener, CodingAssistant assistant)
        {
            _speechListener = speechListener;
            _assistant = assistant;

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ForeColor = Color.Lime;
            Font = new Font("Consolas", 9f, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Width = 520;
            Height = 360;
            Opacity = 0.92;

            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 800, 600);
            Location = new Point(workingArea.Right - Width - MarginSize, workingArea.Bottom - Height - MarginSize);

            _statusLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Speech listener: initialising...",
                BackColor = Color.Black,
                ForeColor = Color.DeepSkyBlue
            };

            _transcriptBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.Black,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                DetectUrls = false
            };

            _promptInput = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(24, 24, 24),
                ForeColor = Color.Gray,
                BorderStyle = BorderStyle.FixedSingle,
                Text = Placeholder
            };

            _solveButton = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                Text = "Solve",
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Lime
            };

            _solveButton.Click += (_, _) => SolveFromPrompt();
            _promptInput.KeyDown += HandlePromptKeyDown;
            _promptInput.GotFocus += (_, _) => ClearPlaceholder();
            _promptInput.LostFocus += (_, _) => RestorePlaceholderIfEmpty();
            _speechListener.TranscriptAvailable += HandleTranscriptAvailable;

            Controls.Add(_transcriptBox);
            Controls.Add(_solveButton);
            Controls.Add(_promptInput);
            Controls.Add(_statusLabel);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyStealthWindowStyles();
            _statusLabel.Text = "Speech listener: ready";
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int WsExLayered = 0x00080000;
                const int WsExToolWindow = 0x00000080;
                var cp = base.CreateParams;
                cp.ExStyle |= WsExLayered | WsExToolWindow;
                return cp;
            }
        }

        private void HandlePromptKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                SolveFromPrompt();
                e.SuppressKeyPress = true;
            }
        }

        private void SolveFromPrompt()
        {
            var prompt = _promptInput.Text;
            if (string.IsNullOrWhiteSpace(prompt) || prompt == Placeholder)
            {
                return;
            }

            AppendMessage("You", prompt);
            var response = _assistant.GenerateResponse(prompt);
            AppendMessage("Agent", response);
            _promptInput.Clear();
            RestorePlaceholderIfEmpty();
        }

        private void HandleTranscriptAvailable(object? sender, SpeechTranscriptEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => HandleTranscriptAvailable(sender, e)));
                return;
            }

            AppendMessage("Interviewer", $"{e.Text} (confidence {e.Confidence:P0})");
            _promptInput.Text = e.Text;
            _promptInput.ForeColor = Color.White;
            _promptInput.SelectionStart = _promptInput.Text.Length;
            _statusLabel.Text = "Speech listener: capturing";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _speechListener.Stop();
        }

        private void AppendMessage(string speaker, string message)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"[{DateTime.Now:HH:mm:ss}] {speaker}:");
            builder.AppendLine(message);
            builder.AppendLine();

            _transcriptBox.SelectionStart = _transcriptBox.TextLength;
            _transcriptBox.SelectedText = builder.ToString();
            _transcriptBox.ScrollToCaret();
        }

        private void ClearPlaceholder()
        {
            if (_promptInput.Text == Placeholder)
            {
                _promptInput.Clear();
                _promptInput.ForeColor = Color.White;
            }
        }

        private void RestorePlaceholderIfEmpty()
        {
            if (string.IsNullOrWhiteSpace(_promptInput.Text))
            {
                _promptInput.Text = Placeholder;
                _promptInput.ForeColor = Color.Gray;
            }
        }

        private void ApplyStealthWindowStyles()
        {
            const int WsExTransparent = 0x00000020;
            const int GwlExstyle = -20;
            var exStyle = GetWindowLong(Handle, GwlExstyle);
            SetWindowLong(Handle, GwlExstyle, exStyle | WsExTransparent);
            SetWindowDisplayAffinity(Handle, (uint)DisplayAffinity.ExcludeFromCapture);
        }

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

        private enum DisplayAffinity : uint
        {
            None = 0,
            Monitor = 1,
            ExcludeFromCapture = 11
        }
    }
}
