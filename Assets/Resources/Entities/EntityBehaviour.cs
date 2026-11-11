using UnityEngine;

public class EntityBehaviour : MonoBehaviour
{
	protected int orbCount;
	protected bool attackMode = false;

	private Vector2 bodyVelocity;
	private bool blastMode;
	private TagHandle orbTag;

	protected virtual void Awake()
	{
		orbTag = TagHandle.GetExistingTag("Orb");
	}

	protected void EntityMovementHandling(
		Rigidbody bodyRigidBody,
		Vector2 inputDir,
		float moveSpeed,
		float moveFriction = 1f,
		float blastSpeedMultiplier = 2f
	)
	{
		if (moveFriction == 0f)
			Debug.LogError("EntityBehaviour.moveFriction is 0. Movement can\'t be executed.");

		float _moveSpeed = (blastMode && blastSpeedMultiplier > 1f) ? moveSpeed * blastSpeedMultiplier : moveSpeed;

		moveFriction = Mathf.Abs(moveFriction);
		bodyVelocity = Vector2.Lerp(bodyVelocity, inputDir * _moveSpeed, Time.fixedDeltaTime * moveFriction);
		bodyRigidBody.linearVelocity = new Vector3(bodyVelocity.x, bodyRigidBody.linearVelocity.y, bodyVelocity.y);
	}

	protected void AddOrbCount(GameObject orbObject)
	{
		if (!orbObject.CompareTag(orbTag)) return;

		orbCount++;
		EventBus.IncreaseOrb?.Invoke();
		Debug.Log("ORB: " + orbCount.ToString());
	}

	protected async void ActivateBlastMode(float blastDuration, int minRequiredBlastOrb, AudioSource blastSound = null)
	{
		// Debug.Log("ORB COUNT FOR BLAST: " + orbCount.ToString());
		if (blastMode || orbCount < minRequiredBlastOrb) return;
		Debug.Log("ATTACK MODE TRIGGERED");

		blastMode = true;
		orbCount -= minRequiredBlastOrb;
		blastSound?.Play();

		await Awaitable.WaitForSecondsAsync(blastDuration);
		blastMode = false;
	}
}
