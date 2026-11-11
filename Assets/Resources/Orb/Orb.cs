using System.Linq;
using UnityEngine;

public class Orb : MonoBehaviour
{
	[SerializeField] private float obtainedWaitTime;

	public bool orbActive { get; private set; } = true;

	private Collider orbCollider;
	private TagHandle playerTag;
	private TagHandle enemyTag;
	private const float rotationSpeed = 45f;

	private void Start()
	{
		playerTag = TagHandle.GetExistingTag("Player");
		enemyTag = TagHandle.GetExistingTag("Enemy");
		orbCollider = gameObject.GetComponent<Collider>();
	}

	private void Update()
	{
		transform.eulerAngles += new Vector3(0f, rotationSpeed, 0f) * Time.deltaTime;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.CompareTag(playerTag) || other.CompareTag(enemyTag))) return;
		OnOrbObtained();
	}

	private async void OnOrbObtained()
	{
		Renderer renderer = GetComponent<Renderer>();
		renderer.enabled = false;
		orbCollider.enabled = false;
		orbActive = false;

		await Awaitable.WaitForSecondsAsync(obtainedWaitTime);

		renderer.enabled = true;
		orbCollider.enabled = true;
		orbActive = true;
	}
}
