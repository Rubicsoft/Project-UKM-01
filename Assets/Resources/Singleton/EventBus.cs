using System;
using UnityEngine;

public class EventBus : MonoBehaviour
{
	public static EventBus Instance { get; private set; }


	public static Action<bool> SetPlayerActive;
	public static Action IncreaseOrb;


	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		// DontDestroyOnLoad(gameObject);

		// SetPlayerActive?.Invoke(false);
	}
}
