using UnityEngine;

public class EnemyController : EntityBehaviour
{
	[SerializeField] private float moveSpeed;
	[SerializeField] private float moveFriction = 1f;
	[SerializeField] private float blastDuration;
	[SerializeField] private float blastSpeedMultiplier;
	[SerializeField] private int minRequiredBlastOrb;
	[SerializeField] private float targetDetectionRadius;
	[SerializeField] private LayerMask targetDetectionLayer = ~0;
	[SerializeField] private AudioSource blastAudio;

	private enum FindMode { Orb, Ball }

	private Vector3 moveDirection;
	private Rigidbody bodyRigidBody;
	private bool needTarget = true;
	private Vector3 targetPosition = new();
	private FindMode findMode;
	// private bool blastMode = false;

	protected override void Awake()
	{
		base.Awake();

		bodyRigidBody = gameObject.GetComponent<Rigidbody>();
	}

	private void Update()
	{
		// if (orbCount >= minRequiredBlastOrb) blastMode = true;
		findMode = blastMode ? FindMode.Ball : FindMode.Orb;

		if (GlobalTarget.Instance != null)
			FollowObject(targetPosition, out moveDirection);
		else
			Debug.LogWarning($"{name} has no access to GlobalTarget singleton");

		if (orbCount >= minRequiredBlastOrb) ActivateBlastMode(blastDuration, minRequiredBlastOrb, blastAudio);
	}

	private void FixedUpdate()
	{
		if (needTarget) FindTargetPosition();
		else CheckTargetCompletion();

		Vector2 _moveDir = new (moveDirection.x, moveDirection.z);
		EntityMovementHandling(bodyRigidBody, _moveDir, moveSpeed, moveFriction, blastSpeedMultiplier);
	}

	private void OnTriggerEnter(Collider other)
	{
		AddOrbCount(other.gameObject);
	}

	private void FollowObject(Vector3 target, out Vector3 direction)
	{
		direction = (target - transform.position).normalized;
	}

	private void FindTargetPosition()
	{
		Collider[] hitColliders = Physics.OverlapSphere(transform.position, targetDetectionRadius, targetDetectionLayer);

		Vector3 _targetPosition = new();
		float closestDistance = Mathf.Infinity;
		// bool targetFound = false;


		switch (findMode)
		{
			case FindMode.Ball:
				if (GlobalTarget.Instance != null)
					targetPosition = GlobalTarget.playerPosition;
				break;
			case FindMode.Orb:
				foreach (Collider _collider in hitColliders)
				{
					if (_collider.gameObject == this.gameObject) continue;
					if (!_collider.CompareTag(orbTag)) continue;
					else if (!_collider.gameObject.GetComponent<Orb>().orbActive) continue;

					Vector3 directionToTarget = _collider.transform.position - transform.position;
					float targetDistance = directionToTarget.sqrMagnitude;

					if (targetDistance < closestDistance)
					{
						closestDistance = targetDistance;
						_targetPosition = _collider.transform.position;
					}

					targetPosition = _targetPosition;
					needTarget = false;
				}
				break;
		}


		// foreach (Collider _collider in hitColliders)
		// {
		// 	if (_collider.gameObject == this.gameObject) continue;

		// 	switch (findMode)
		// 	{
		// 		case FindMode.Orb:
		// 			if (!_collider.CompareTag(orbTag)) continue;
		// 			else if (!_collider.gameObject.GetComponent<Orb>().orbActive) continue;
		// 			break;
		// 		case FindMode.Ball:
		// 			if (!(_collider.CompareTag(playerTag) || _collider.CompareTag(enemyTag))) continue;
		// 			break;
		// 		default: continue;
		// 	}

		// 	Vector3 directionToTarget = _collider.transform.position - transform.position;
		// 	float targetDistance = directionToTarget.sqrMagnitude;

		// 	if (targetDistance < closestDistance)
		// 	{
		// 		closestDistance = targetDistance;
		// 		_targetPosition = _collider.transform.position;
		// 	}

		// 	targetFound = true;
		// }

		// if (targetFound) targetPosition = _targetPosition;
		if (findMode == FindMode.Orb) needTarget = false;

		Debug.Log($"{name} target position: {_targetPosition}");
	}

	private void CheckTargetCompletion()
	{
		// Vector3 directionToTarget = targetPosition - transform.position;
		// float targetDistance = directionToTarget.sqrMagnitude;

		if (findMode == FindMode.Orb)
		{
			Vector3 directionToTarget = targetPosition - transform.position;
			float targetDistance = directionToTarget.sqrMagnitude;

			if (targetDistance <= 0.128f)
				needTarget = true;
		}


		// switch (findMode)
		// {
		// 	case FindMode.Orb:
		// 		Vector3 directionToTarget = targetPosition - transform.position;
		// 		float targetDistance = directionToTarget.sqrMagnitude;

		// 		if (targetDistance <= 0.128f)
		// 			needTarget = true;

		// 		break;
		// 	case FindMode.Ball:
		// 		await Awaitable.WaitForSecondsAsync(blastDuration);
		// 		blastMode = false;
		// 		break;
		// }


		// if (targetDistance <= 0.128f)
		// {
		// 	needTarget = true;
		// 	blastMode = false;
		// }
	}
}
