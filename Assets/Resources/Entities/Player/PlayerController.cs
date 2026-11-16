using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerController : EntityBehaviour
{
	[SerializeField] private float moveSpeed;
	[SerializeField] private float moveFriction = 1f;
	[SerializeField] private float blastDuration;
	[SerializeField] private float blastSpeedMultiplier;
	[SerializeField] private int minRequiredBlastOrb;
	[SerializeField] private AudioSource blastAudio;
	[SerializeField] private Transform cameraInitialTransform;
	[SerializeField] private float cameraFov;

	private Rigidbody bodyRigidBody;
	private Collider bodyCollider;
	private Renderer playerRenderer;
	private GameObject playerCameraObj;
	private Camera playerCam;
	private Vector3 camPivotTransform;
	private Vector3 currentCamPosition;
	private bool cameraFollow = true;

	private InputAction moveInput;
	private InputAction attackModeInput;

	protected override void Awake()
	{
		base.Awake();

		bodyRigidBody = gameObject.GetComponent<Rigidbody>();
		bodyCollider = gameObject.GetComponent<Collider>();
		playerRenderer = gameObject.GetComponent<Renderer>();

		if (cameraInitialTransform != null)
		{
			playerCameraObj = new GameObject("Player Camera");

			camPivotTransform = cameraInitialTransform.transform.localPosition;
			currentCamPosition = cameraInitialTransform.transform.position;
			Destroy(cameraInitialTransform.gameObject);

			playerCameraObj.tag = "MainCamera";
			playerCam = playerCameraObj.AddComponent<Camera>();
			playerCameraObj.AddComponent<AudioListener>();

			playerCam.clearFlags = CameraClearFlags.Skybox;
			playerCam.fieldOfView = cameraFov;
			UniversalAdditionalCameraData cameraData = playerCam.GetUniversalAdditionalCameraData();
			cameraData.renderPostProcessing = true;
			cameraData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
		}
		else Debug.LogError("No camera initial transform is available");

		moveInput = InputSystem.actions.FindAction("Move");
		attackModeInput = InputSystem.actions.FindAction("Attack");
	}

	private void OnEnable()
	{
		EventBus.SetPlayerActive += gameObject.SetActive;
		attackModeInput.performed += AttackModeActive;
		OnEntityHit += OnPlayerDamage;
		GlobalVariable.ResetGameState += OnPlayerStateReset;
	}

	private void OnDisable()
	{
		EventBus.SetPlayerActive -= gameObject.SetActive;
		attackModeInput.performed -= AttackModeActive;
		OnEntityHit -= OnPlayerDamage;
		GlobalVariable.ResetGameState -= OnPlayerStateReset;
	}

	private void Start()
	{
		if (GlobalVariable.Instance != null) GlobalVariable.playerMinRequiredOrb = minRequiredBlastOrb;
	}

	private void OnTriggerEnter(Collider other)
	{
		AddOrbCount(other.gameObject);
	}

	private void Update()
	{
		if (GlobalTarget.Instance != null) GlobalTarget.playerPosition = transform.position;
		if (GlobalVariable.Instance != null) GlobalVariable.playerOrbCount = orbCount;
	}

	private void LateUpdate()
	{
		CameraTransform();
	}

	private void FixedUpdate()
	{
		if (GlobalVariable.Instance != null) if (!GlobalVariable.playerMovable) return;

		EntityMovementHandling(
			bodyRigidBody,
			moveInput.ReadValue<Vector2>().normalized,
			moveSpeed, moveFriction,
			blastSpeedMultiplier
		);
	}


	private void CameraTransform()
	{
		if (!cameraFollow) return;

		Vector3 _camPosition = transform.position + camPivotTransform;
		currentCamPosition = Vector3.Lerp(currentCamPosition, _camPosition, Time.deltaTime * 5f);
		playerCameraObj.transform.position = currentCamPosition;
		playerCameraObj.transform.LookAt(gameObject.transform, Vector3.up);
	}

	private void AttackModeActive(InputAction.CallbackContext context)
	{
		if (GlobalVariable.Instance != null) if (!GlobalVariable.playerMovable) return;

		ActivateBlastMode(blastDuration, minRequiredBlastOrb, blastAudio);
	}

	private void OnPlayerDamage(GameObject hitEntity)
	{
		if (blastMode) return;

		playerRenderer.enabled = false;
		cameraFollow = false;

		if (GlobalVariable.Instance != null)
		{
			GlobalVariable.playerMovable = false;
			GlobalVariable.gameOver = true;
			GlobalVariable.OnGameOver?.Invoke();
		}

		Debug.Log("Player died");
	}

	private void OnPlayerStateReset()
	{
		bodyRigidBody.linearVelocity = Vector3.zero;
		playerRenderer.enabled = true;
		cameraFollow = true;

		Debug.Log("Player state reset");
	}
}
