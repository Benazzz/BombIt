using System.Windows;
using System.Windows.Controls;
using BombIt.Client.Commands;
using BombIt.Client.Dialogs;
using BombIt.Client.Services;
using BombIt.Client.Settings;
using BombIt.Shared.DTOs;

namespace BombIt.Client.Mediators;

// Mediator Pattern - ConcreteMediator
// Koordinuoja lobby valdiklius (Colleagues): vienam pasikeitus, tarpininkas atnaujina kitus.
public sealed class LobbyMediator : ILobbyMediator
{
    private static readonly string[] MapChoices = { "Random", "Classic", "Desert", "Custom" };

    // Colleagues
    public required Button RoundsMinusButton { get; init; }
    public required Button RoundsPlusButton { get; init; }
    public required Button TimeMinusButton { get; init; }
    public required Button TimePlusButton { get; init; }
    public required Button UndoSettingsButton { get; init; }
    public required Button ResetSettingsButton { get; init; }
    public required Button EditCustomColorsButton { get; init; }
    public required TextBlock RoundsValueText { get; init; }
    public required TextBlock TimeValueText { get; init; }
    public required TextBlock LastActionText { get; init; }
    public required ComboBox MapChoiceCombo { get; init; }

    private readonly Window _owner;
    private readonly SignalRClient _signalRClient;

    // Command Pattern - tarpininkas naudoja komandas nustatymams keisti
    private readonly MatchSettings _settings = new();
    private readonly SettingsCommandInvoker _invoker = new();
    private MapThemeDto? _customTheme;

    public LobbyMediator(Window owner, SignalRClient signalRClient)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(signalRClient);
        _owner = owner;
        _signalRClient = signalRClient;
    }

    public bool CanUndo => _invoker.CanUndo;

    public void Initialize()
    {
        MapChoiceCombo.ItemsSource = MapChoices;
        MapChoiceCombo.SelectedIndex = 0;
        RefreshSettingsUi();
    }

    public async Task NotifyAsync(LobbyAction action)
    {
        switch (action)
        {
            case LobbyAction.RoundsDecrease:
                Execute(new ChangeRoundsCommand(_settings, _settings.Rounds - 1));
                break;
            case LobbyAction.RoundsIncrease:
                Execute(new ChangeRoundsCommand(_settings, _settings.Rounds + 1));
                break;
            case LobbyAction.TimeDecrease:
                Execute(new ChangeRoundTimeCommand(_settings, _settings.RoundTimeSeconds - MatchSettings.RoundTimeStep));
                break;
            case LobbyAction.TimeIncrease:
                Execute(new ChangeRoundTimeCommand(_settings, _settings.RoundTimeSeconds + MatchSettings.RoundTimeStep));
                break;
            case LobbyAction.ResetDefaults:
                Execute(new ResetSettingsCommand(_settings));
                break;
            case LobbyAction.Undo:
                _invoker.Undo();
                RefreshSettingsUi();
                break;
            case LobbyAction.MapChoiceChanged:
                OnMapChoiceChanged();
                break;
            case LobbyAction.EditCustomColors:
                OpenCustomThemeDialog();
                break;
            case LobbyAction.StartGame:
                await StartGameAsync();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(action), action, null);
        }
    }

    private void Execute(ISettingsCommand command)
    {
        _invoker.ExecuteCommand(command);
        RefreshSettingsUi();
    }

    private void OnMapChoiceChanged()
    {
        bool isCustom = MapChoiceCombo.SelectedItem as string == "Custom";
        EditCustomColorsButton.Visibility = isCustom ? Visibility.Visible : Visibility.Collapsed;
        if (isCustom) OpenCustomThemeDialog();
    }

    private void OpenCustomThemeDialog()
    {
        var dialog = new CustomThemeDialog(_customTheme) { Owner = _owner };
        if (dialog.ShowDialog() == true)
            _customTheme = dialog.Result;
        else if (_customTheme == null)
            MapChoiceCombo.SelectedIndex = 0; // atšaukė pirmą kartą -> atgal į Random
    }

    private async Task StartGameAsync()
    {
        var mapChoice = MapChoiceCombo.SelectedItem as string ?? "Random";
        if (mapChoice == "Custom" && _customTheme != null)
            await _signalRClient.StartCustomGameAsync(_settings.Rounds, _settings.RoundTimeSeconds, _customTheme);
        else
            await _signalRClient.StartGameAsync(_settings.Rounds, _settings.RoundTimeSeconds, mapChoice);

        _invoker.ClearHistory(); // Command Pattern
        RefreshSettingsUi();
    }

    // Vienoje vietoje atnaujina VISUS priklausomus valdiklius
    private void RefreshSettingsUi()
    {
        RoundsValueText.Text = _settings.Rounds.ToString();
        TimeValueText.Text = $"{_settings.RoundTimeSeconds} s";

        RoundsMinusButton.IsEnabled = _settings.Rounds > MatchSettings.MinRounds;
        RoundsPlusButton.IsEnabled = _settings.Rounds < MatchSettings.MaxRounds;
        TimeMinusButton.IsEnabled = _settings.RoundTimeSeconds > MatchSettings.MinRoundTime;
        TimePlusButton.IsEnabled = _settings.RoundTimeSeconds < MatchSettings.MaxRoundTime;
        ResetSettingsButton.IsEnabled = !_settings.IsDefault;
        UndoSettingsButton.IsEnabled = _invoker.CanUndo;

        LastActionText.Text = _invoker.LastDescription is { } last ? $"Last: {last}" : string.Empty;
    }
}