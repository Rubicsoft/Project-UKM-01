using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[SerializeField] private float moveSpeed;
	[SerializeField] private Transform cameraInitialTransform;

	private Rigidbody bodyRigidBody;
	private GameObject playerCameraObj;
	private Camera playerCam;

	private Vector2 bodyVelocity;
	private Vector3 camPivotTransform;
	private Vector3 currentCamPosition;

	private InputAction moveInput;

	private void Awake()
	{
		bodyRigidBody = gameObject.GetComponent<Rigidbody>();
		if (bodyRigidBody == null)
			bodyRigidBody = gameObject.AddComponent<Rigidbody>();

		if (cameraInitialTransform != null)
		{
			playerCameraObj = new GameObject("Player Camera");

			camPivotTransform = transform.position + cameraInitialTransform.transform.position;
			currentCamPosition = cameraInitialTransform.transform.position;
			Destroy(cameraInitialTransform.gameObject);

			playerCameraObj.tag = "MainCamera";
			playerCam = playerCameraObj.AddComponent<Camera>();
			playerCameraObj.AddComponent<AudioListener>();

			playerCam.clearFlags = CameraClearFlags.Skybox;
		}
		else Debug.LogError("No camera initial transform is available");
	}

	private void Start()
	{
		moveInput = InputSystem.actions.FindAction("Move");
		moveInput.Enable();
	}

	private void Update()
	{
		CameraTransform();
	}

	private void FixedUpdate()
	{
		Vector2 inputDir = moveInput.ReadValue<Vector2>();
		Vector2 _bodyVelocity = inputDir * moveSpeed;

		bodyVelocity = Vector2.Lerp(bodyVelocity, inputDir * moveSpeed, Time.fixedDeltaTime);
		bodyRigidBody.linearVelocity = new Vector3(bodyVelocity.x, bodyRigidBody.linearVelocity.y, bodyVelocity.y);
	}


	private void CameraTransform()
	{
		Vector3 _camPosition = transform.position + camPivotTransform;
		currentCamPosition = Vector3.Lerp(currentCamPosition, _camPosition, Time.deltaTime * 5f);
		playerCameraObj.transform.position = currentCamPosition;
		playerCameraObj.transform.LookAt(gameObject.transform);
	}
}
