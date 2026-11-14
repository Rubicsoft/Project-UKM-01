using UnityEngine;

public class GlobalTarget : MonoBehaviour
{
	public static GlobalTarget Instance { get; private set; }


	public static Vector3 playerPosition;


	private void Start()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}
}
