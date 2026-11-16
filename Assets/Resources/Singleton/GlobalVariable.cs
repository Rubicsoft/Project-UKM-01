using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GlobalVariable : MonoBehaviour
{
	public static GlobalVariable Instance { get; private set; }


	// Global variables
	public static int enemyCount = 0;
	public static int maxEnemyCount = 0;
	public static int playerOrbCount = 0;
	public static int playerMinRequiredOrb = 0;

	public static bool playerMovable = false;
	public static bool gameStarted = false;
	public static bool gameOver = false;

	// Global events
	public static Action OnGameStarted;
	public static Action OnGameOver;
	public static Action ResetGameState;

	// Game input
	private InputAction startGameInput;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;

		startGameInput = InputSystem.actions?.FindAction("Start");
	}

	private void OnEnable()
	{
		ResetGameState += OnGameStateReset;
		startGameInput.performed += StartGame;
	}

	private void OnDisable()
	{
		ResetGameState -= OnGameStateReset;
		startGameInput.performed -= StartGame;
	}

	private void StartGame(InputAction.CallbackContext context)
	{
		if (gameStarted) return;

		gameStarted = true;
		playerMovable = true;
		OnGameStarted?.Invoke();
		Debug.Log("GAME STARTED!");
	}

	private void OnGameStateReset()
	{
		if (!gameOver) return;

		playerMovable = false;
		gameStarted = false;
		gameOver = false;

		enemyCount = maxEnemyCount;

		Debug.Log("Game state reset");
	}
}
