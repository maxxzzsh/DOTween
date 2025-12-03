using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class PanelController : IUIState
{
    private readonly PanelView _view;
    private readonly Action _onClosePanel;
    private readonly IFadeService _fadeService;
    private readonly ISoundPlayer _soundPlayer;
    private readonly Score _score;
    private readonly ISaver _saver;

    public PanelController(PanelView view, Action onClosePanel, IFadeService fadeService, 
                          ISoundPlayer soundPlayer, Score score, ISaver saver)
    {
        _view = view;
        _onClosePanel = onClosePanel;
        _fadeService = fadeService;
        _soundPlayer = soundPlayer;
        _score = score;
        _saver = saver;
    }

    public void Enter()
    {
        _view.SubscribeOnClose(OnCloseButtonClicked);
        _view.SubscribeOnCollect(OnCollectButtonClicked);
        UpdateScoreText();
        
        _view.gameObject.SetActive(true);
        _fadeService.FadeIn(_view.PanelImage, 0.5f);
    }

    public async void Exit()
    {
        _view.UnsubscribeOnClose(OnCloseButtonClicked);
        _view.UnsubscribeOnCollect(OnCollectButtonClicked);
        _fadeService.FadeOut(_view.PanelImage, 0.3f);

        
        try
        {
            await Task.Delay(300);
            _view.gameObject.SetActive(false);
        }
        catch (OperationCanceledException)
        {
            _view.gameObject.SetActive(false);
        }
        SaveScore();       
    }

    private void OnCloseButtonClicked()
    {
        _soundPlayer.PlayCloseSound();
        _onClosePanel?.Invoke();
    }

    private void OnCollectButtonClicked()
    {
        _score.AddScore(1);
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        _view.ScoreText.text = $"Score: {_score.CurrentScore}";
    }

    private void SaveScore()
    {
        _saver.SaveScore(_score.CurrentScore);
    }
}