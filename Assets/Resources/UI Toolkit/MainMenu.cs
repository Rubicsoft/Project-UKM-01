using UnityEngine;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
	private UIDocument mainMenuUiDoc;
	private VisualElement rootVisualElement;

	private void Awake()
	{
		mainMenuUiDoc = gameObject.GetComponent<UIDocument>();
	}

	private void Start()
	{
		if (mainMenuUiDoc != null) CacheElement();

		if (GlobalVariable.Instance == null) gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		GlobalVariable.OnGameStarted += DisableMainMenu;
		GlobalVariable.ResetGameState -= OnGameStateReset;
	}

	private void OnDisable()
	{
		GlobalVariable.OnGameStarted -= DisableMainMenu;
		GlobalVariable.ResetGameState -= OnGameStateReset;
	}

	private void CacheElement()
	{
		rootVisualElement = mainMenuUiDoc.rootVisualElement;
	}

	private void DisableMainMenu()
	{
		if (rootVisualElement != null)
			rootVisualElement.visible = false;
	}

	private void OnGameStateReset()
	{
		if (rootVisualElement != null)
			rootVisualElement.visible = true;
	}
}
