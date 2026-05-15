using Terminal.Gui;
using Chatbot.Core.Config.Models;
using Chatbot.Tui.Ui.Presentation;

namespace Chatbot.Tui.Ui.Views;

/// <summary>
/// Renders the terminal chat interface and collects user input for the active conversation.
/// Reference package: Terminal.Gui.
/// </summary>
/// <remarks>
/// In the project ownership model, ChatWindow is the terminal presentation layer.
/// It owns transcript rendering, terminal-specific visuals, and user input capture
/// for the active chat surface.
/// See <see href="https://gui-cs.github.io/Terminal.Gui/">Terminal.Gui documentation</see>
/// for the terminal UI framework used here.
/// </remarks>
/// <author>Tristan Brand</author>
/// <seealso cref="Ui.TerminalGuiChatApp"/>
/// <seealso cref="Core.Session"/>
public sealed class ChatWindow : Window
{
    // UI text and theme accents are injected so the view stays config-driven.
    private readonly ChatbotConfig _chatbotConfig;
    private readonly DisplayConfig _displayConfig;

    // Messages are rendered into a scrollable canvas because each card can have a different size.
    private readonly ScrollView _messageScroll;
    private readonly View _messageCanvas;
    private readonly List<View> _messageCanvasViews = [];
    private readonly TranscriptSurface _transcriptSurface;

    // The input area stays fixed at the bottom of the terminal.
    private readonly FrameView _inputFrame;
    private readonly Label _prompt;
    private readonly TextField _input;

    // Chatbot typing state fields.
    private bool _showTypingIndicator;
    private string _typingLabel = string.Empty;
    private bool _awaitingStartupAcknowledgement;
    private TaskCompletionSource<StartupScreenResult>? _startupAcknowledgement;
    private TextField? _startupNameInput;

    private TaskCompletionSource<string?>? _nextInput;

    public ChatWindow(ChatbotConfig chatbotConfig, DisplayConfig displayConfig) : base(chatbotConfig?.Bot?.Name ?? "Chat")
    {
        _chatbotConfig = chatbotConfig ?? throw new ArgumentNullException(nameof(chatbotConfig));
        _displayConfig = displayConfig ?? throw new ArgumentNullException(nameof(displayConfig));
        (_messageScroll, _messageCanvas, _inputFrame, _prompt, _input) = CreateComponents();
        _transcriptSurface = new TranscriptSurface(_chatbotConfig, _displayConfig)
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = 1
        };
        InitializeLayout();
    }

    private (
        ScrollView MessageScroll,
        View MessageCanvas,
        FrameView InputFrame,
        Label Prompt,
        TextField Input) CreateComponents()
    {
        // Terminal.Gui owns the real console size, so the window fills the available terminal space.
        X = 0;
        Y = 0;
        Width = Dim.Fill();
        Height = Dim.Fill();

        var messageCanvas = new View
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        var messageScroll = new ScrollView
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill(4),
            ContentSize = new Size(1, 1),
            ShowVerticalScrollIndicator = true,
            ShowHorizontalScrollIndicator = false
        };

        var inputFrame = new FrameView(_chatbotConfig.UiText.InputSectionTitle)
        {
            X = 0,
            Y = Pos.AnchorEnd(4),
            Width = Dim.Fill(),
            Height = 4,
        };

        var prompt = new Label(_chatbotConfig.UiText.InputPromptLabel)
        {
            X = 1,
            Y = 1,
        };

        var input = new TextField(string.Empty)
        {
            X = Pos.Right(prompt) + 1,
            Y = 1,
            Width = Dim.Fill(2),
        };

        return (messageScroll, messageCanvas, inputFrame, prompt, input);
    }

    private void InitializeLayout()
    {
        _messageScroll.Add(_messageCanvas);
        Add(_messageScroll);

        KeyDown += OnWindowKeyDown;
        _input.KeyDown += OnInputKeyDown;
        _inputFrame.Add(_prompt, _input);
        Add(_inputFrame);
    }

    public void ShowStartupScreen(
        IReadOnlyList<string> asciiArt,
        string tipsHeader,
        IReadOnlyList<string> tips)
    {
        ArgumentNullException.ThrowIfNull(asciiArt);
        ArgumentNullException.ThrowIfNull(tipsHeader);
        ArgumentNullException.ThrowIfNull(tips);

        ClearMessageCanvas();
        SetStartupMode(true);

        int availableWidth = GetMessageRegionWidth();
        int y = 1;

        foreach (string line in asciiArt)
        {
            int artWidth = Math.Max(1, line.Length);

            AddMessageCanvasView(new Label(line)
            {
                X = CenterHorizontally(artWidth, availableWidth),
                Y = y++,
                Width = artWidth,
                ColorScheme = CreateAccentScheme(_displayConfig.Theme.Accent)
            });
        }

        string namePrompt = "Enter name to start chatting :";
        const int startupInputWidth = 24;
        int startupInputFrameWidth = startupInputWidth + 2;
        int promptBlockWidth = namePrompt.Length + 1 + startupInputFrameWidth;
        int promptX = CenterHorizontally(promptBlockWidth, availableWidth);

        AddMessageCanvasView(new Label(namePrompt)
        {
            X = promptX,
            Y = y + 1,
            Width = namePrompt.Length,
            ColorScheme = CreateAccentScheme(_displayConfig.Theme.Accent)
        });

        var startupInputFrame = new FrameView()
        {
            X = promptX + namePrompt.Length + 1,
            Y = y,
            Width = startupInputFrameWidth,
            Height = 3,
            ColorScheme = CreateAccentScheme(_displayConfig.Theme.Accent)
        };

        _startupNameInput = new TextField("Guest")
        {
            X = 1,
            Y = 0,
            Width = startupInputWidth,
            ColorScheme = CreateBodyScheme()
        };
        _startupNameInput.KeyDown += OnStartupNameInputKeyDown;
        startupInputFrame.Add(_startupNameInput);
        AddMessageCanvasView(startupInputFrame);

        string shortcutText = "[enter] : continue  |  [esc] : exit";
        int shortcutX = CenterHorizontally(shortcutText.Length, availableWidth);

        AddMessageCanvasView(new Label(shortcutText)
        {
            X = shortcutX,
            Y = y + 3,
            Width = shortcutText.Length,
            ColorScheme = CreateAccentScheme(_displayConfig.Theme.Accent)
        });

        _awaitingStartupAcknowledgement = true;
        _startupAcknowledgement = new TaskCompletionSource<StartupScreenResult>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        _startupNameInput.SetFocus();

        _messageScroll.ContentSize = new Size(Math.Max(1, availableWidth), y + 4);
        _messageScroll.ContentOffset = new Point(0, 0);
        _messageScroll.SetNeedsDisplay();
    }

    public Task<StartupScreenResult> WaitForStartupAcknowledgementAsync()
    {
        if (_startupAcknowledgement is null)
            return Task.FromResult(new StartupScreenResult(true, "Guest"));

        return _startupAcknowledgement.Task;
    }

    public void ApplyTheme()
    {
        _inputFrame.ColorScheme = CreateAccentScheme(_displayConfig.Theme.Accent);
        _prompt.ColorScheme = CreateAccentScheme(_displayConfig.Theme.UserMessage);
        _input.ColorScheme = CreateBodyScheme();
        _transcriptSurface.ApplyTheme();
    }

    // Session awaits this task whenever it needs the next user-entered line.
    public Task<string?> WaitForInputAsync()
    {
        SetStartupMode(false);

        if (_nextInput is not null && !_nextInput.Task.IsCompleted)
            return _nextInput.Task;

        _nextInput = new TaskCompletionSource<string?>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        _input.Text = string.Empty;
        _input.SetFocus();

        return _nextInput.Task;
    }

    public void RenderMessages(IReadOnlyList<ChatMessageViewModel> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);

        SetStartupMode(false);
        EnsureTranscriptSurface();

        int availableWidth = GetMessageRegionWidth();
        int transcriptHeight = _transcriptSurface.SetTranscript(
            messages,
            _showTypingIndicator,
            _typingLabel,
            availableWidth);

        _messageScroll.ContentSize = new Size(
            Math.Max(1, availableWidth),
            Math.Max(transcriptHeight + 1, _messageScroll.Bounds.Height));

        ScrollToBottom();
    }

    public void ShowTypingIndicator(string label)
    {
        _typingLabel = label;
        _showTypingIndicator = true;
    }

    public void HideTypingIndicator()
    {
        _showTypingIndicator = false;
        _typingLabel = string.Empty;
    }

    private int GetMessageRegionWidth()
    {
        int width = _messageScroll.Bounds.Width;
        if (width <= 0)
            width = Frame.Width;

        return Math.Max(30, width - 1);
    }

    private void SetStartupMode(bool enabled)
    {
        _inputFrame.Visible = !enabled;
        _messageScroll.Height = enabled ? Dim.Fill() : Dim.Fill(4);
    }

    private static int CenterHorizontally(int contentWidth, int availableWidth)
    {
        return Math.Max(1, (availableWidth - contentWidth) / 2);
    }

    private void OnWindowKeyDown(KeyEventEventArgs args)
    {
        if (!_awaitingStartupAcknowledgement || args.KeyEvent.Key != Key.Esc)
            return;

        args.Handled = true;
        CompleteStartupAcknowledgement(false);
    }

    private void OnStartupNameInputKeyDown(KeyEventEventArgs args)
    {
        if (!_awaitingStartupAcknowledgement)
            return;

        if (args.KeyEvent.Key == Key.Enter)
        {
            args.Handled = true;
            CompleteStartupAcknowledgement(true);
            return;
        }

        if (args.KeyEvent.Key == Key.Esc)
        {
            args.Handled = true;
            CompleteStartupAcknowledgement(false);
        }
    }

    private void CompleteStartupAcknowledgement(bool acknowledged)
    {
        _awaitingStartupAcknowledgement = false;
        SetStartupMode(false);
        _input.Text = string.Empty;

        string enteredName = _startupNameInput?.Text?.ToString()?.Trim() ?? string.Empty;
        if (_startupNameInput is not null)
        {
            _startupNameInput.KeyDown -= OnStartupNameInputKeyDown;
            _startupNameInput = null;
        }

        TaskCompletionSource<StartupScreenResult>? startupPending = _startupAcknowledgement;
        _startupAcknowledgement = null;
        startupPending?.SetResult(new StartupScreenResult(acknowledged, enteredName));
    }

    private void ScrollToBottom()
    {
        // Keep the newest message in view whenever the transcript is refreshed.
        int visibleHeight = Math.Max(1, _messageScroll.Bounds.Height);
        int contentHeight = Math.Max(1, _messageScroll.ContentSize.Height);
        int top = Math.Max(0, contentHeight - visibleHeight);

        _messageScroll.ContentOffset = new Point(0, top);
        _messageScroll.SetNeedsDisplay();
    }

    private void ClearMessageCanvas()
    {
        for (int i = _messageCanvasViews.Count - 1; i >= 0; i--)
        {
            View view = _messageCanvasViews[i];
            _messageCanvas.Remove(view);
        }
        _messageCanvasViews.Clear();
    }

    private void AddMessageCanvasView(View view)
    {
        _messageCanvasViews.Add(view);
        _messageCanvas.Add(view);
    }

    private void EnsureTranscriptSurface()
    {
        if (_messageCanvasViews.Count == 1 && ReferenceEquals(_messageCanvasViews[0], _transcriptSurface))
            return;

        ClearMessageCanvas();
        AddMessageCanvasView(_transcriptSurface);
    }

    private static int EstimateWrappedLineCount(string text, int width)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 1;

        string[] lines = text.Replace("\r\n", "\n").Split('\n');
        int total = 0;

        foreach (string line in lines)
        {
            int len = Math.Max(1, line.Length);
            total += (int)Math.Ceiling(len / (double)Math.Max(1, width));
        }

        return Math.Max(1, total);
    }

    private static string WrapText(string text, int width)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        int safeWidth = Math.Max(1, width);
        string[] sourceLines = text.Replace("\r\n", "\n").Split('\n');
        var wrappedLines = new List<string>();

        foreach (string sourceLine in sourceLines)
        {
            if (string.IsNullOrEmpty(sourceLine))
            {
                wrappedLines.Add(string.Empty);
                continue;
            }

            string remaining = sourceLine.TrimEnd();
            while (remaining.Length > safeWidth)
            {
                int breakIndex = remaining.LastIndexOf(' ', Math.Min(safeWidth, remaining.Length - 1));
                if (breakIndex <= 0)
                    breakIndex = safeWidth;

                wrappedLines.Add(remaining[..breakIndex].TrimEnd());
                remaining = remaining[breakIndex..].TrimStart();
            }

            wrappedLines.Add(remaining);
        }

        return string.Join('\n', wrappedLines);
    }

    private static int GetLongestLineLength(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text
            .Replace("\r\n", "\n")
            .Split('\n')
            .Max(line => line.Length);
    }

    private ColorScheme CreateRoleScheme(ChatMessageKind role)
    {
        string hex = role switch
        {
            ChatMessageKind.User => _displayConfig.Theme.UserMessage,
            ChatMessageKind.Bot => _displayConfig.Theme.BotMessage,
            _ => _displayConfig.Theme.Muted
        };

        return CreateAccentScheme(hex);
    }

    // Message bodies stay neutral; sender/title and borders carry the theme accents.
    private static ColorScheme CreateBodyScheme()
    {
        return CreateScheme(Color.White, Color.Black);
    }

    private static ColorScheme CreateAccentScheme(string hex)
    {
        Color accent = ToTerminalColor(hex);
        return CreateScheme(accent, Color.Black);
    }

    private static ColorScheme CreateScheme(Color foreground, Color background)
    {
        var attr = Application.Driver.MakeAttribute(foreground, background);

        return new ColorScheme
        {
            Normal = attr,
            Focus = attr,
            HotNormal = attr,
            HotFocus = attr
        };
    }

    private static Color ToTerminalColor(string hex)
    {
        // DisplayConfig stays platform-neutral with hex colors; the TUI maps them to the nearest terminal color.
        string normalized = hex.Trim().ToUpperInvariant();

        return normalized switch
        {
            "#000000" => Color.Black,
            "#0000AF" => Color.Blue,
            "#00FFFF" => Color.BrightCyan,
            "#D7AF00" => Color.BrightYellow,
            "#875FD7" => Color.BrightMagenta,
            "#AF0000" => Color.BrightRed,
            "#585858" => Color.Gray,
            "#FFFFFF" => Color.White,
            _ => Color.White
        };
    }

    private sealed class TranscriptSurface : View
    {
        private readonly ChatbotConfig _chatbotConfig;
        private readonly DisplayConfig _displayConfig;
        private IReadOnlyList<ChatMessageViewModel> _messages = Array.Empty<ChatMessageViewModel>();
        private bool _showTypingIndicator;
        private string _typingLabel = string.Empty;
        private int _availableWidth = 30;
        private ColorScheme? _bodyScheme;
        private ColorScheme? _botScheme;
        private ColorScheme? _userScheme;
        private ColorScheme? _mutedScheme;

        public TranscriptSurface(ChatbotConfig chatbotConfig, DisplayConfig displayConfig)
        {
            _chatbotConfig = chatbotConfig;
            _displayConfig = displayConfig;
            CanFocus = false;
            DrawContent += _ => DrawTranscript();
        }

        public void ApplyTheme()
        {
            _bodyScheme = CreateBodyScheme();
            _botScheme = CreateAccentScheme(_displayConfig.Theme.BotMessage);
            _userScheme = CreateAccentScheme(_displayConfig.Theme.UserMessage);
            _mutedScheme = CreateAccentScheme(_displayConfig.Theme.Muted);
        }

        public int SetTranscript(
            IReadOnlyList<ChatMessageViewModel> messages,
            bool showTypingIndicator,
            string typingLabel,
            int availableWidth)
        {
            _messages = messages;
            _showTypingIndicator = showTypingIndicator;
            _typingLabel = typingLabel ?? string.Empty;
            _availableWidth = Math.Max(30, availableWidth);

            int height = MeasureTranscriptHeight();
            Height = Math.Max(1, height);
            SetNeedsDisplay();
            return height;
        }

        private int MeasureTranscriptHeight()
        {
            if (_messages.Count == 0)
                return 3;

            int y = 1;

            foreach (ChatMessageViewModel message in _messages)
            {
                ComputeCardMetrics(message.SenderName, message.Body, out _, out _, out _, out int cardHeight);
                y += cardHeight + 1;
            }

            if (_showTypingIndicator)
            {
                ComputeCardMetrics(_chatbotConfig.Bot.Name, _typingLabel, out _, out _, out _, out int cardHeight);
                y += cardHeight + 1;
            }

            return Math.Max(3, y + 1);
        }

        private void DrawTranscript()
        {
            ClearSurface();

            if (_messages.Count == 0)
            {
                DrawLine(1, 1, _chatbotConfig.UiText.EmptyChatText, _mutedScheme ?? CreateBodyScheme());
                return;
            }

            int y = 1;
            foreach (ChatMessageViewModel message in _messages)
            {
                DrawCard(message.SenderName, message.Body, message.Kind, message.AlignRight, y, out int consumedHeight);
                y += consumedHeight + 1;
            }

            if (_showTypingIndicator)
            {
                DrawCard(_chatbotConfig.Bot.Name, _typingLabel, ChatMessageKind.Bot, false, y, out _);
            }
        }

        private void DrawCard(
            string senderName,
            string body,
            ChatMessageKind kind,
            bool alignRight,
            int y,
            out int cardHeight)
        {
            ComputeCardMetrics(senderName, body, out string wrappedBody, out int innerWidth, out int cardWidth, out cardHeight);

            int x = alignRight
                ? Math.Max(1, _availableWidth - cardWidth - 2)
                : 1;

            string title = $" {senderName} ";
            string topBorder = "+" + new string('-', Math.Max(0, cardWidth - 2)) + "+";
            string bottomBorder = topBorder;
            string[] bodyLines = wrappedBody.Length == 0 ? [""] : wrappedBody.Split('\n');

            ColorScheme borderScheme = kind switch
            {
                ChatMessageKind.User => _userScheme ?? CreateBodyScheme(),
                ChatMessageKind.Bot => _botScheme ?? CreateBodyScheme(),
                _ => _mutedScheme ?? CreateBodyScheme()
            };

            DrawLine(x, y, OverlayTitle(topBorder, title), borderScheme);

            for (int i = 0; i < bodyLines.Length; i++)
            {
                string paddedBody = bodyLines[i].PadRight(innerWidth);
                DrawLine(x, y + 1 + i, "> " + paddedBody, _bodyScheme ?? CreateBodyScheme());
            }

            DrawLine(x, y + cardHeight - 1, bottomBorder, borderScheme);
        }

        private void ComputeCardMetrics(
            string senderName,
            string body,
            out string wrappedBody,
            out int innerWidth,
            out int cardWidth,
            out int cardHeight)
        {
            int maxCardWidth = Math.Max(24, Math.Min(_availableWidth - 4, (int)(_availableWidth * 0.65)));
            int desiredTextWidth = Math.Max(senderName.Length, GetLongestLineLength(body));
            innerWidth = Math.Clamp(desiredTextWidth + 2, 16, maxCardWidth - 2);
            wrappedBody = WrapText(body, innerWidth - 2);
            int bodyLines = Math.Max(1, wrappedBody.Split('\n').Length);
            cardWidth = innerWidth;
            cardHeight = bodyLines + 2;
        }

        private void ClearSurface()
        {
            int width = Math.Max(1, Bounds.Width);
            int height = Math.Max(1, Bounds.Height);
            string blank = new string(' ', width);

            for (int y = 0; y < height; y++)
            {
                DrawLine(0, y, blank, _bodyScheme ?? CreateBodyScheme());
            }
        }

        private void DrawLine(int x, int y, string text, ColorScheme scheme)
        {
            if (y < 0 || y >= Bounds.Height || x >= Bounds.Width)
                return;

            string visible = text.Length > Bounds.Width - x
                ? text[..Math.Max(0, Bounds.Width - x)]
                : text;

            Application.Driver.SetAttribute(scheme.Normal);
            Move(x, y);
            Application.Driver.AddStr(visible);
        }

        private static string OverlayTitle(string border, string title)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Length >= border.Length - 2)
                return border;

            char[] chars = border.ToCharArray();
            for (int i = 0; i < title.Length; i++)
            {
                chars[1 + i] = title[i];
            }
            return new string(chars);
        }
    }

    private void OnInputKeyDown(KeyEventEventArgs args)
    {
        if (args.KeyEvent.Key != Key.Enter)
            return;

        args.Handled = true;

        if (_awaitingStartupAcknowledgement)
        {
            CompleteStartupAcknowledgement(true);
            return;
        }

        string text = _input.Text?.ToString()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(text))
            return;

        TaskCompletionSource<string?>? pending = _nextInput;
        if (pending is null || pending.Task.IsCompleted)
            return;

        _input.Text = string.Empty;
        _nextInput = null;
        pending.SetResult(text);
    }
}
