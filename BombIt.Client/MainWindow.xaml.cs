using System.Windows;
using System.Windows.Input;
using BombIt.Client.Services;
using BombIt.Client.Rendering;
using BombIt.Shared.Commands;
using BombIt.Shared.DTOs;
using BombIt.Shared.Enums;
using BombIt.Client.Commands;
using BombIt.Client.Settings;
using BombIt.Client.Dialogs;
using System.Windows.Controls;
using BombIt.Client.Mediators;


namespace BombIt.Client;

public partial class MainWindow : Window
{
    private readonly SignalRClient _signalRClient;
    private readonly GameRenderer _renderer;
    private Direction _currentDirection = Direction.None;
    private string _myConnectionId = string.Empty;

    // Command Pattern
   // private readonly MatchSettings _matchSettings = new();
    //private readonly SettingsCommandInvoker _settingsInvoker = new();
    //private MapThemeDto? _customTheme;

    // Mediator Pattern
    private readonly ILobbyMediator _lobby;

    public MainWindow()
    {
        InitializeComponent();
        _signalRClient = new SignalRClient();
        _signalRClient.Connected += OnConnected;
        _signalRClient.GameStateReceived += OnGameStateReceived;
        _renderer = new GameRenderer(MapCanvas);
        //MapChoiceCombo.ItemsSource = new[] { "Random", "Classic", "Desert", "Custom" };
        //MapChoiceCombo.SelectedIndex = 0;
        //RefreshSettingsUi();
        
        // Mediator Pattern
        _lobby = new LobbyMediator(this, _signalRClient)
        {
            RoundsMinusButton = RoundsMinusButton,
            RoundsPlusButton = RoundsPlusButton,
            TimeMinusButton = TimeMinusButton,
            TimePlusButton = TimePlusButton,
            UndoSettingsButton = UndoSettingsButton,
            ResetSettingsButton = ResetSettingsButton,
            EditCustomColorsButton = EditCustomColorsButton,
            RoundsValueText = RoundsValueText,
            TimeValueText = TimeValueText,
            LastActionText = LastActionText,
            MapChoiceCombo = MapChoiceCombo
        };
        _lobby.Initialize();
    }

    private async void ConnectButton_Click(object sender, RoutedEventArgs e)
    {
        ConnectButton.IsEnabled = false;
        StatusText.Text = "Connecting...";
        try
        {
            bool joined = await _signalRClient.StartAsync();
            if (!joined)
            {
                StatusText.Text = "Server is full (max 4 players).";
                ConnectButton.IsEnabled = true;
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Connection failed: {ex.Message}";
            ConnectButton.IsEnabled = true;
        }
    }

    /*private async void StartGameButton_Click(object sender, RoutedEventArgs e)
    {
        var mapChoice = MapChoiceCombo.SelectedItem as string ?? "Random";
        if (mapChoice == "Custom" && _customTheme != null)
            await _signalRClient.StartCustomGameAsync(_matchSettings.Rounds, _matchSettings.RoundTimeSeconds, _customTheme);
        else
            await _signalRClient.StartGameAsync(_matchSettings.Rounds, _matchSettings.RoundTimeSeconds, mapChoice);
        _settingsInvoker.ClearHistory(); // Command Pattern
        RefreshSettingsUi();
    }

    // Command Pattern
    private void RoundsMinus_Click(object sender, RoutedEventArgs e) =>
        RunSettingsCommand(new ChangeRoundsCommand(_matchSettings, _matchSettings.Rounds - 1));

    private void RoundsPlus_Click(object sender, RoutedEventArgs e) =>
        RunSettingsCommand(new ChangeRoundsCommand(_matchSettings, _matchSettings.Rounds + 1));

    private void TimeMinus_Click(object sender, RoutedEventArgs e) =>
        RunSettingsCommand(new ChangeRoundTimeCommand(_matchSettings, _matchSettings.RoundTimeSeconds - MatchSettings.RoundTimeStep));

    private void TimePlus_Click(object sender, RoutedEventArgs e) =>
        RunSettingsCommand(new ChangeRoundTimeCommand(_matchSettings, _matchSettings.RoundTimeSeconds + MatchSettings.RoundTimeStep));

    private void ResetSettings_Click(object sender, RoutedEventArgs e) =>
        RunSettingsCommand(new ResetSettingsCommand(_matchSettings));

    private void UndoSettings_Click(object sender, RoutedEventArgs e)
    {
        _settingsInvoker.Undo();
        RefreshSettingsUi();
    }

    private void RunSettingsCommand(ISettingsCommand command)
    {
        _settingsInvoker.ExecuteCommand(command);
        RefreshSettingsUi();
    }

    private void RefreshSettingsUi()
    {
        RoundsValueText.Text = _matchSettings.Rounds.ToString();
        TimeValueText.Text = $"{_matchSettings.RoundTimeSeconds} s";

        RoundsMinusButton.IsEnabled = _matchSettings.Rounds > MatchSettings.MinRounds;
        RoundsPlusButton.IsEnabled = _matchSettings.Rounds < MatchSettings.MaxRounds;
        TimeMinusButton.IsEnabled = _matchSettings.RoundTimeSeconds > MatchSettings.MinRoundTime;
        TimePlusButton.IsEnabled = _matchSettings.RoundTimeSeconds < MatchSettings.MaxRoundTime;
        ResetSettingsButton.IsEnabled = !_matchSettings.IsDefault;
        UndoSettingsButton.IsEnabled = _settingsInvoker.CanUndo;

        LastActionText.Text = _settingsInvoker.LastDescription is { } last ? $"Last: {last}" : string.Empty;
    }
*/
    private async void OnConnected(string connectionId)
    {
        _myConnectionId = connectionId;
        try
        {
            var map = await _signalRClient.GetMapAsync();

            await Dispatcher.InvokeAsync(() =>
            {
                StatusText.Text = $"Connected! ID: {connectionId}";
                _renderer.DrawMap(map);
                ConnectButton.Visibility = Visibility.Collapsed;
            });
        }
        catch (Exception ex)
        {
            await Dispatcher.InvokeAsync(() =>
            {
                StatusText.Text = $"Error: {ex.Message}";
            });
        }
    }

    private int _currentMapVersion = -1;

    private void OnGameStateReceived(GameStateDto state)
    {
        if (state.MapVersion > _currentMapVersion)
        {
            _currentMapVersion = state.MapVersion;
            Task.Run(async () =>
            {
                var map = await _signalRClient.GetMapAsync();
                Dispatcher.Invoke(() => _renderer.DrawMap(map));
            });
        }

        Dispatcher.Invoke(() =>
        {
            var me = state.Players.FirstOrDefault(p => p.PlayerId == _myConnectionId);
            bool amIDead = me != null && !me.IsAlive;
            bool amISpectator = me != null && me.IsSpectator;

            if (state.Phase == GamePhase.Lobby)
            {
                LobbyPanel.Visibility = Visibility.Visible;
                CountdownPanel.Visibility = Visibility.Hidden;
                SidePanel.Visibility = Visibility.Hidden;
                MapCanvas.Visibility = Visibility.Hidden;
                DeathPanel.Visibility = Visibility.Hidden;
                ResultPanel.Visibility = Visibility.Hidden;
                SpectatorPanel.Visibility = Visibility.Hidden;

                PlayersListText.Text = $"Players connected: {state.Players.Count}/4";

                bool isHost = state.HostConnectionId == _myConnectionId;
                StartGameButton.Visibility = isHost ? Visibility.Visible : Visibility.Collapsed;
                HostSettingsPanel.Visibility = isHost ? Visibility.Visible : Visibility.Collapsed;
            }
            else if (state.Phase == GamePhase.Countdown)
            {
                LobbyPanel.Visibility = Visibility.Hidden;
                CountdownPanel.Visibility = Visibility.Visible;
                SidePanel.Visibility = Visibility.Hidden;
                MapCanvas.Visibility = Visibility.Visible;
                DeathPanel.Visibility = Visibility.Hidden;
                ResultPanel.Visibility = Visibility.Hidden;
                SpectatorPanel.Visibility = Visibility.Hidden;

                CountdownAnnouncementText.Text = state.Announcement;
                int seconds = (state.CountdownValue / 30) + 1;
                CountdownText.Text = seconds.ToString();
            }
            else if (state.Phase == GamePhase.Playing)
            {
                LobbyPanel.Visibility = Visibility.Hidden;
                CountdownPanel.Visibility = Visibility.Hidden;
                SidePanel.Visibility = Visibility.Visible;
                MapCanvas.Visibility = Visibility.Visible;
                ResultPanel.Visibility = Visibility.Hidden;

                DeathPanel.Visibility = amIDead && !amISpectator ? Visibility.Visible : Visibility.Hidden;
                SpectatorPanel.Visibility = amISpectator ? Visibility.Visible : Visibility.Hidden;

                int min = state.RoundTimeLeftSeconds / 60;
                int sec = state.RoundTimeLeftSeconds % 60;
                TimeLeftText.Text = $"{min}:{sec:D2}";
                UpdateMatchInfo(state);
            }
            else if (state.Phase == GamePhase.RoundEnd || state.Phase == GamePhase.MatchEnd)
            {
                LobbyPanel.Visibility = Visibility.Hidden;
                CountdownPanel.Visibility = Visibility.Hidden;
                SidePanel.Visibility = Visibility.Visible;
                MapCanvas.Visibility = Visibility.Visible;
                DeathPanel.Visibility = Visibility.Hidden;
                ResultPanel.Visibility = Visibility.Visible;
                SpectatorPanel.Visibility = Visibility.Hidden;

                ResultText.Text = state.Announcement;
                ResultScoresText.Text = BuildScoresText(state);
                UpdateMatchInfo(state);
            }

            _renderer.DrawDynamicState(state);
        });
    }

    /*private void MapChoiceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        bool isCustom = MapChoiceCombo.SelectedItem as string == "Custom";
        EditCustomColorsButton.Visibility = isCustom ? Visibility.Visible : Visibility.Collapsed;
        if (isCustom) OpenCustomThemeDialog();
    }

    private void EditCustomColors_Click(object sender, RoutedEventArgs e) => OpenCustomThemeDialog();

    private void OpenCustomThemeDialog()
    {
        var dialog = new CustomThemeDialog(_customTheme) { Owner = this };
        if (dialog.ShowDialog() == true)
            _customTheme = dialog.Result;
        else if (_customTheme == null)
            MapChoiceCombo.SelectedIndex = 0; // atšaukė pirmą kartą -> atgal į Random
    }*/

    private void UpdateMatchInfo(GameStateDto state)
    {
        RoundText.Text = state.IsSuddenDeath
            ? "SUDDEN DEATH!"
            : state.IsTieBreak
                ? "TIE-BREAK"
                : $"Round {state.CurrentRound}/{state.TotalRounds}";
        ScoresText.Text = BuildScoresText(state);
    }

    private string BuildScoresText(GameStateDto state)
    {
        var lines = state.Players
            .Where(p => p.IsInMatch)
            .OrderByDescending(p => p.Score)
            .Select(p => $"{p.Name}{(p.PlayerId == _myConnectionId ? " (you)" : "")}: {p.Score}");

        return string.Join(Environment.NewLine, lines);
    }

    private async void Window_KeyDown(object sender, KeyEventArgs e)
    {
        // Command Pattern (per Mediator)
        if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control
            && HostSettingsPanel.Visibility == Visibility.Visible && _lobby.CanUndo)
        {
            await _lobby.NotifyAsync(LobbyAction.Undo);
            return;
        }



        if (e.Key == Key.Enter)
        {
            await _signalRClient.SendInputAsync(new PlayerInputCommand { Direction = _currentDirection, PlaceBomb = true });
            return;
        }

        var direction = e.Key switch
        {
            Key.W or Key.Up => Direction.Up,
            Key.S or Key.Down => Direction.Down,
            Key.A or Key.Left => Direction.Left,
            Key.D or Key.Right => Direction.Right,
            _ => _currentDirection
        };

        if (direction != _currentDirection)
        {
            _currentDirection = direction;
            await _signalRClient.SendInputAsync(new PlayerInputCommand { Direction = direction, PlaceBomb = false });
        }
    }

    private async void Window_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) return;

        _currentDirection = Direction.None;
        await _signalRClient.SendInputAsync(new PlayerInputCommand { Direction = Direction.None, PlaceBomb = false });
    }

        // Mediator Pattern 
    private async void StartGameButton_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.StartGame);

    private async void RoundsMinus_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.RoundsDecrease);

    private async void RoundsPlus_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.RoundsIncrease);

    private async void TimeMinus_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.TimeDecrease);

    private async void TimePlus_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.TimeIncrease);

    private async void ResetSettings_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.ResetDefaults);

    private async void UndoSettings_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.Undo);


    private async void MapChoiceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.MapChoiceChanged);

    private async void EditCustomColors_Click(object sender, RoutedEventArgs e) =>
        await _lobby.NotifyAsync(LobbyAction.EditCustomColors);





}