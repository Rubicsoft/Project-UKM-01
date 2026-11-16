using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class GameOver : MonoBehaviour
{
	private UIDocument gameOverUiDoc;
	private VisualElement rootVisualElement;
	private InputAction restartInput;

	private void Awake()
	{
		restartInput = InputSystem.actions?.FindAction("Restart Game");
		gameOverUiDoc = gameObject.GetComponent<UIDocument>();
	}

	private void Start()
	{
		if (gameOverUiDoc != null)
		{
			CacheElements();
			rootVisualElement.visible = false;
		}
	}

	private void OnEnable()
	{
		restartInput.performed += RestartGame;
		GlobalVariable.OnGameOver += ShowOnGameOver;
		GlobalVariable.ResetGameState += OnGameOverStateReset;
	}

	private void OnDisable()
	{
		restartInput.performed -= RestartGame;
		GlobalVariable.OnGameOver -= ShowOnGameOver;
		GlobalVariable.ResetGameState -= OnGameOverStateReset;
	}

	private void CacheElements()
	{
		rootVisualElement = gameOverUiDoc.rootVisualElement;
	}

	private void RestartGame(InputAction.CallbackContext context)
	{
		if (GlobalVariable.Instance != null)
			GlobalVariable.ResetGameState?.Invoke();
	}

	private void ShowOnGameOver()
	{
		rootVisualElement.visible = true;
	}

	private void OnGameOverStateReset()
	{
		rootVisualElement.visible = false;
	}
}
