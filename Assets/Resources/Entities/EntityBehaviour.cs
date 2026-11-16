using System;
using UnityEngine;

public class EntityBehaviour : MonoBehaviour
{
	public bool blastMode { get; protected set; } = false;

	protected bool entityActive = true;
	protected int orbCount;
	protected bool attackMode = false;

	protected TagHandle playerTag;
	protected TagHandle enemyTag;
	protected TagHandle orbTag;

	public Action<GameObject> OnEntityHit;

	private Vector2 bodyVelocity;
	private Vector3 entityOrigin;


	protected virtual void Awake()
	{
		playerTag = TagHandle.GetExistingTag("Player");
		enemyTag = TagHandle.GetExistingTag("Enemy");
		orbTag = TagHandle.GetExistingTag("Orb");
	}

	private void Start()
	{
		entityOrigin = transform.position;
		if (GlobalVariable.Instance != null) entityActive = false;
	}

	private void OnEnable()
	{
		GlobalVariable.OnGameStarted += OnEntityEnabled;
		GlobalVariable.ResetGameState += OnGameStateReset;
	}

	private void OnDisable()
	{
		GlobalVariable.OnGameStarted -= OnEntityEnabled;
		GlobalVariable.ResetGameState -= OnGameStateReset;
	}

	private void OnEntityEnabled()
	{
		entityActive = true;
	}

	protected void EntityMovementHandling(
		Rigidbody bodyRigidBody,
		Vector2 inputDir,
		float moveSpeed,
		float moveFriction = 1f,
		float blastSpeedMultiplier = 2f
	)
	{
		if (!entityActive) return;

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
		if (!entityActive) return;
		if (blastMode || orbCount < minRequiredBlastOrb) return;

		Debug.Log("ATTACK MODE TRIGGERED");

		blastMode = true;
		orbCount -= minRequiredBlastOrb;
		blastSound?.Play();

		await Awaitable.WaitForSecondsAsync(blastDuration);
		blastMode = false;
	}

	private void OnGameStateReset()
	{
		entityActive = true;
		orbCount = 0;
		attackMode = false;
		bodyVelocity = Vector2.zero;
		transform.position = entityOrigin;

		Debug.Log($"{name} state reset");
	}
}
