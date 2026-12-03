using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuWidget : MonoBehaviour
{
    [SerializeField] private Button startButton, quitButton;
    [SerializeField] private InputActionAsset playerControls;
    [SerializeField] private Image selectionImage;
    [SerializeField] private ToonCircle toonCircle;
    [SerializeField] private float startGameDelay;

    private Button currentButton;

    private InputAction leftAction;
    private InputAction rightAction;
    private InputAction selectAction;

    private void Awake()
    {
        SetInputActions();
        BindInputActions();
        EnableInputActions();
    }

    private void Start()
    {
        startButton.onClick.AddListener(() => StartCoroutine(StartGameSequence(startGameDelay)));
        quitButton.onClick.AddListener(() => ServiceLocator.GetService<IGameService>().QuitGame());

        selectionImage.transform.position = startButton.transform.position;

        currentButton = startButton;
    }

    private void SetCurrentButton(Button button)
    {
        currentButton = button;
        if (currentButton == startButton)
        {
            selectionImage.transform.position = startButton.transform.position;
        }
        if (currentButton == quitButton)
        {
            selectionImage.transform.position = quitButton.transform.position;
        }
        Debug.Log($"Current Button: {button.name}");
    }

    private void BindInputActions()
    {
        leftAction.performed += context => SetCurrentButton(startButton);
        rightAction.performed += context => SetCurrentButton(quitButton);
        selectAction.performed += context => currentButton.onClick.Invoke();
    }

    void EnableInputActions()
    {
        leftAction.Enable();
        rightAction.Enable();
        selectAction.Enable();
    }

    public void DisableInputActions()
    {
        leftAction.Disable();
        rightAction.Disable();
        selectAction.Disable();
    }

    private void SetInputActions()
    {
        Debug.Log("Binding Actions..");
        leftAction = playerControls.FindActionMap("Player").FindAction("Left");
        rightAction = playerControls.FindActionMap("Player").FindAction("Right");
        selectAction = playerControls.FindActionMap("Player").FindAction("Select");
    }

    private IEnumerator StartGameSequence(float startDelay)
    {
        toonCircle.StartCircleTween(new Vector3(Screen.width/2, Screen.height/2, 0), 0.0f);
        yield return new WaitForSeconds(startDelay);
        ServiceLocator.GetService<ILevelLoadService>().InitializeHub();
    }
}
