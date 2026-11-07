using UnityEngine;

public class OrbSound : MonoBehaviour
{
	private AudioSource audioSource;

	private void Awake()
	{
		audioSource = GetComponent<AudioSource>();
	}

	private void OnEnable()
	{
		EventBus.IncreaseOrb += audioSource.Play;
	}

	private void OnDisable()
	{
		EventBus.IncreaseOrb -= audioSource.Play;
	}
}
