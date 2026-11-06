using UnityEngine;

public class Orb : MonoBehaviour
{
	[SerializeField] private float obtainedWaitTime;

	private TagHandle playerTag;
	private bool collsionActive = true;
	private const float rotationSpeed = 45f;

	private void Start()
	{
		playerTag = TagHandle.GetExistingTag("Player");
	}

	private void Update()
	{
		transform.eulerAngles += new Vector3(0f, rotationSpeed, 0f) * Time.deltaTime;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag(playerTag)) return;

		if (collsionActive && EventBus.Instance != null) EventBus.IncreaseOrb?.Invoke();
		OrbTimer();
	}

	private async void OrbTimer()
	{
		Renderer renderer = GetComponent<Renderer>();
		renderer.enabled = false;
		collsionActive = false;

		await Awaitable.WaitForSecondsAsync(obtainedWaitTime);

		renderer.enabled = true;
		collsionActive = true;
	}
}
