using UnityEngine;

public class UISwitcher : MonoBehaviour
{
    [SerializeField] private MainScreenView mainScreenView;
    [SerializeField] private PanelView panelView;

    private IUIState _currentState;
    private MainScreenController _mainScreenController;
    private PanelController _panelController;

    private void Start()
    {
        InitializeControllers();
        SwitchToMainScreen();
    }

    private void InitializeControllers()
    {
        var serviceLocator = ServiceLocator.Instance;
        var score = new Score();
        var saver = serviceLocator.GetService<ISaver>();

        _mainScreenController = new MainScreenController(
            mainScreenView,
            () => SwitchToPanel(),
            serviceLocator.GetService<ISoundPlayer>()
        );

        _panelController = new PanelController(
            panelView,
            () => SwitchToMainScreen(),
            serviceLocator.GetService<IFadeService>(),
            serviceLocator.GetService<ISoundPlayer>(),
            score,
            saver
        );
    }

    private void SwitchToMainScreen()
    {
        SwitchState(_mainScreenController);
    }

    private void SwitchToPanel()
    {
        SwitchState(_panelController);
    }

    private void SwitchState(IUIState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState?.Enter();
    }
}