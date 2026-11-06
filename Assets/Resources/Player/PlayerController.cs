using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
	[SerializeField] private float moveSpeed;
	[SerializeField] private float moveFriction = 1f;
	[SerializeField] private float blastDuration;
	[SerializeField] private float blastSpeedMultiplier;
	[SerializeField] private Transform cameraInitialTransform;
	[SerializeField] private float cameraFov;

	private Rigidbody bodyRigidBody;
	private GameObject playerCameraObj;
	private Camera playerCam;

	private Vector2 bodyVelocity;
	private Vector3 camPivotTransform;
	private Vector3 currentCamPosition;

	private int orbCount = 0;
	private bool attackMode = false;

	private InputAction moveInput;
	private InputAction attackModeInput;

	private void Awake()
	{
		bodyRigidBody = gameObject.GetComponent<Rigidbody>();
		// bodyRigidBody ??= gameObject.AddComponent<Rigidbody>();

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
		EventBus.IncreaseOrb += AddOrbCount;
		attackModeInput.performed += AttackModeActive;
	}

	private void OnDisable()
	{
		EventBus.SetPlayerActive -= gameObject.SetActive;
		EventBus.IncreaseOrb -= AddOrbCount;
		attackModeInput.performed -= AttackModeActive;
	}

	private void Start()
	{

	}

	private void Update()
	{
		CameraTransform();
	}

	private void FixedUpdate()
	{
		Vector2 inputDir = moveInput.ReadValue<Vector2>().normalized;

		if (moveFriction == 0f)
			Debug.LogError("PlayerController.moveFriction is 0. Movement can\'t be executed.");

		moveFriction = Mathf.Abs(moveFriction);
		float _moveSpeed = (attackMode && blastSpeedMultiplier > 1f) ? moveSpeed * blastSpeedMultiplier : moveSpeed;
		bodyVelocity = Vector2.Lerp(bodyVelocity, inputDir * _moveSpeed, Time.fixedDeltaTime * moveFriction);
		bodyRigidBody.linearVelocity = new Vector3(bodyVelocity.x, bodyRigidBody.linearVelocity.y, bodyVelocity.y);
	}


	private void CameraTransform()
	{
		Vector3 _camPosition = transform.position + camPivotTransform;
		currentCamPosition = Vector3.Lerp(currentCamPosition, _camPosition, Time.deltaTime * 5f);
		playerCameraObj.transform.position = currentCamPosition;
		playerCameraObj.transform.LookAt(gameObject.transform, Vector3.up);
	}

	public void AddOrbCount()
	{
		orbCount++;
		Debug.Log("ORB: " + orbCount.ToString());
	}

	private async void AttackModeActive(InputAction.CallbackContext context)
	{
		const int ORB_REQUIRED = 5;

		if (attackMode || orbCount < ORB_REQUIRED) return;

		attackMode = true;
		orbCount -= ORB_REQUIRED;
		Debug.Log("ORB " + orbCount.ToString());
		await Awaitable.WaitForSecondsAsync(blastDuration);
		attackMode = false;
	}
}
