using System.Collections.Generic;
using UnityEngine;

public class GlobalTarget : MonoBehaviour
{
	public static GlobalTarget Instance { get; private set; }

	public static List<Vector3> orbPositions;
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
