using UnityEngine;
using UnityEngine.UIElements;

public class GameOver : MonoBehaviour
{
	private UIDocument gameOverUiDoc;

	private VisualElement rootVisualElement;

	private void Awake()
	{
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
		GlobalVariable.OnGameOver += ShowOnGameOver;
	}

	private void OnDisable()
	{
		GlobalVariable.OnGameOver -= ShowOnGameOver;
	}

	private void CacheElements()
	{
		rootVisualElement = gameOverUiDoc.rootVisualElement;
	}

	private void ShowOnGameOver()
	{
		rootVisualElement.visible = true;
	}
}
