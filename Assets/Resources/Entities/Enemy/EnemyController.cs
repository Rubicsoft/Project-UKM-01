using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : EntityBehaviour
{
	[SerializeField] private float moveSpeed;
	[SerializeField] private float moveFriction = 1f;
	[SerializeField] private float blastDuration;
	[SerializeField] private float blastSpeedMultiplier;
	[SerializeField] private int minRequiredBlastOrb;
	[SerializeField] private AudioSource blastAudio;

	private Vector3 moveDirection;
	private Rigidbody bodyRigidBody;

	protected override void Awake()
	{
		base.Awake();

		bodyRigidBody = gameObject.GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (GlobalTarget.Instance != null)
			FollowObject(GlobalTarget.playerPosition, out moveDirection);
		else
			Debug.LogWarning($"{name} has no access to GlobalTarget singleton");

		if (orbCount >= minRequiredBlastOrb) ActivateBlastMode(blastDuration, minRequiredBlastOrb, blastAudio);
	}

	private void FixedUpdate()
	{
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
}
