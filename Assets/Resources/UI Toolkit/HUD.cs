using UnityEngine;
using UnityEngine.UIElements;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Unity.Properties;

public class HUD : MonoBehaviour
{
	private UIDocument hudUiDoc;

	private const string orbCountName = "OrbCount";
	private const string enemyCountName = "EnemyCount";

	private VisualElement rootVisualElement;
	private Label orbCountLabel;
	private Label enemyCountLabel;

	public event PropertyChangedEventHandler OnPropertyChanged;

	private string _orbCountString;
	private string _enemyCountString;


	[CreateProperty]
	public string orbCountString
	{
		get => _orbCountString;
		set
		{
			if (_orbCountString == value) return;
			_orbCountString = value;
			RegisterPropertyChanged();
		}
	}

	[CreateProperty]
	public string enemyCountString
	{
		get => _enemyCountString;
		set
		{
			if (_enemyCountString == value) return;
			_enemyCountString = value;
			RegisterPropertyChanged();
		}
	}


	private void Awake()
	{
		hudUiDoc = gameObject.GetComponent<UIDocument>();
	}

	private void Start()
	{
		if (hudUiDoc != null)
		{
			CacheUIElement();
			BindUIElement();

			if (GlobalVariable.Instance != null)
				// rootVisualElement.SetEnabled(GlobalVariable.gameStarted);
				rootVisualElement.visible = GlobalVariable.gameStarted;
		}
	}

	private void OnEnable()
	{
		GlobalVariable.OnGameStarted += EnableHUD;
		GlobalVariable.OnGameOver += DisableHUDOnGameOver;
	}

	private void OnDisable()
	{
		GlobalVariable.OnGameStarted -= EnableHUD;
		GlobalVariable.OnGameOver -= DisableHUDOnGameOver;
	}

	private void Update()
	{
		if (GlobalVariable.Instance == null) return;

		orbCountString = UpdateUICountValue(GlobalVariable.playerOrbCount, GlobalVariable.playerMinRequiredOrb);
		enemyCountString = UpdateUICountValue(GlobalVariable.enemyCount, GlobalVariable.maxEnemyCount);
	}

	private void CacheUIElement()
	{
		rootVisualElement = hudUiDoc.rootVisualElement;
		orbCountLabel = rootVisualElement.Q<Label>(orbCountName);
		enemyCountLabel = rootVisualElement.Q<Label>(enemyCountName);
	}

	private void BindUIElement()
	{
		rootVisualElement.dataSource = this;

		orbCountLabel.SetBinding("text", new DataBinding
		{
			dataSourcePath = new PropertyPath(nameof(orbCountString)),
			bindingMode = BindingMode.ToTarget
		});

		enemyCountLabel.SetBinding("text", new DataBinding
		{
			dataSourcePath = new PropertyPath(nameof(enemyCountString)),
			bindingMode = BindingMode.ToTarget
		});
	}

	private void EnableHUD()
	{
		rootVisualElement.visible = true;
	}

	private void DisableHUDOnGameOver()
	{
		rootVisualElement.visible = false;
	}

	private string UpdateUICountValue(int currentValue, int maxValue)
	{
		return $"{currentValue}/{maxValue}";
	}

	private void RegisterPropertyChanged([CallerMemberName] string propertyName = null)
	{
		OnPropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
