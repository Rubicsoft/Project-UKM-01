using UnityEngine;

public class EntityBehaviour : MonoBehaviour
{
	public int orbCount = 0;
	public bool attackMode = false;

	private void OnEnable()
	{
		EventBus.IncreaseOrb += AddOrbCount;
	}

	private void OnDisable()
	{
		EventBus.IncreaseOrb -= AddOrbCount;
	}

	private void AddOrbCount()
	{
		orbCount++;
		Debug.Log("ORB: " + orbCount.ToString());
	}
}
