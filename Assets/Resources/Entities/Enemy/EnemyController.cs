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

	protected override void Awake()
	{
		base.Awake();

		bodyRigidBody = gameObject.GetComponent<Rigidbody>();
	}

	private void Start()
	{
		if (GlobalVariable.Instance != null)
		{
			GlobalVariable.maxEnemyCount++;
			GlobalVariable.enemyCount++;
		}
	}

	private void OnEnable()
	{
		OnEntityHit += OnEnemyDamage;
	}

	private void OnDisable()
	{
		OnEntityHit -= OnEnemyDamage;
	}

	private void Update()
	{
		if (GlobalVariable.Instance != null) if (!GlobalVariable.gameStarted) return;

		findMode = blastMode ? FindMode.Ball : FindMode.Orb;

		if (orbCount >= minRequiredBlastOrb)
		{
			ActivateBlastMode(blastDuration, minRequiredBlastOrb, blastAudio);
			needTarget = true;
		}
	}

	private void FixedUpdate()
	{
		if (GlobalVariable.Instance != null) if (!GlobalVariable.gameStarted) return;

		if (needTarget) FindTargetPosition();
		else CheckTargetCompletion();

		Vector2 _moveDir = new(moveDirection.x, moveDirection.z);
		FollowObject(targetPosition, out moveDirection);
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
		switch (findMode)
		{
			case FindMode.Ball:
				if (GlobalTarget.Instance != null)
					targetPosition = GlobalTarget.playerPosition;
				break;
			case FindMode.Orb:
				Collider[] hitColliders = Physics.OverlapSphere(transform.position, targetDetectionRadius, targetDetectionLayer);
				Vector3 _targetPosition = new();
				float closestDistance = Mathf.Infinity;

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
					else continue;

					targetPosition = _targetPosition;
					needTarget = false;
				}

				break;
		}
	}

	private void CheckTargetCompletion()
	{
		if (findMode == FindMode.Orb)
		{
			Vector3 directionToTarget = targetPosition - transform.position;
			float targetDistance = directionToTarget.sqrMagnitude;

			if (targetDistance <= 0.25f)
				needTarget = true;
		}
	}

	private void OnEnemyDamage(GameObject hitEntity)
	{
		if (blastMode) return;

		if (GlobalVariable.Instance != null) GlobalVariable.enemyCount--;

		Debug.Log($"{name} is Eliminated");
		// Destroy(gameObject);
		gameObject.SetActive(false);
	}
}
