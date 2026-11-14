using UnityEngine;

public class GlobalVariable : MonoBehaviour
{
	public static GlobalVariable Instance { get; private set; }


	// Global variables
	public static int enemyCount = 0;
	public static int maxEnemyCount = 0;
	public static int playerOrbCount = 0;
	public static int playerMinRequiredOrb = 0;


	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}
}
