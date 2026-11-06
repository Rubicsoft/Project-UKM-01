using System;
using UnityEngine;

public class EventBus : MonoBehaviour
{
	public static EventBus Instance { get; private set; }

	public static event Action<bool> SetPlayerActive;


	private void Start()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);

		// SetPlayerActive?.Invoke(false);
	}
}
