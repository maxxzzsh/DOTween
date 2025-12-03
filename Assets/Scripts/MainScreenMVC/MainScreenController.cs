using System;
using UnityEngine;

public class MainScreenController : IUIState
{
    private readonly MainScreenView _view;
    private readonly Action _onOpenPanel;
    private readonly ISoundPlayer _soundPlayer;

    public MainScreenController(MainScreenView view, Action onOpenPanel, ISoundPlayer soundPlayer)
    {
        _view = view;
        _onOpenPanel = onOpenPanel;
        _soundPlayer = soundPlayer;
    }

    public void Enter()
    {
        _view.SubscribeOnOpen(OnOpenButtonClicked);
        _view.gameObject.SetActive(true);
    }

    public void Exit()
    {
        _view.UnsubscribeOnOpen(OnOpenButtonClicked);
        _view.gameObject.SetActive(false);
    }

    private void OnOpenButtonClicked()
    {
        _soundPlayer.PlayOpenSound();
        _onOpenPanel?.Invoke();
    }
}