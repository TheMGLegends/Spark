using System;
using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(Rigidbody))]
    public class FirstPersonController : BaseController
    {
        [Header("Look Settings")]
        [SerializeField, Range(0.01f, 1.0f)] private float mouseSensitivity = 0.1f;
        [SerializeField] private Vector2 mouseRange = new(-90.0f, 90.0f);

        private Vector2 moveInput;
        private Vector2 lookInput;
        private float horizontalRotation;
        private float verticalRotation;

        private Rigidbody rigidbody;
        private IA_FirstPerson firstPerson;

#if UNITY_EDITOR
        private void OnValidate()
        {
            ValidateMouseRange();
        }

        private void ValidateMouseRange()
        {
            if (mouseRange.x > mouseRange.y)
            {
                mouseRange.x = mouseRange.y;
            }
        }
#endif

        protected override void Awake()
        {
            base.Awake();

            rigidbody = GetComponent<Rigidbody>();
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rigidbody.freezeRotation = true;

            firstPerson = new IA_FirstPerson();
        }

        private void OnEnable()
        {
            firstPerson.Player.Enable();
            firstPerson.Player.Interact.performed += OnInteract;
            firstPerson.Player.SecondaryInteract.performed += OnSecondaryInteract;
            firstPerson.Player.Place.performed += OnPlace;
            firstPerson.Player.ToggleBuildMode.performed += OnToggleBuildMode;
            firstPerson.Player.HotbarSelect.performed += OnHotbarSelect;
        }

        private void OnDisable()
        {
            firstPerson.Player.HotbarSelect.performed -= OnHotbarSelect;
            firstPerson.Player.ToggleBuildMode.performed -= OnToggleBuildMode;
            firstPerson.Player.Place.performed -= OnPlace;
            firstPerson.Player.SecondaryInteract.performed -= OnSecondaryInteract;
            firstPerson.Player.Interact.performed -= OnInteract;
            firstPerson.Player.Disable();
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            GetInputs();
        }

        private void FixedUpdate()
        {
            OnMove();
            OnRotate();
        }

        private void LateUpdate()
        {
            OnLook();
        }

        private void OnMove()
        {
            Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
            rigidbody.linearVelocity = moveDirection.normalized * movementSpeed;
        }

        private void OnRotate()
        {
            rigidbody.MoveRotation(Quaternion.Euler(0.0f, horizontalRotation, 0.0f));
        }

        private void OnLook()
        {
            if (!camera) { return; }

            horizontalRotation += lookInput.x * mouseSensitivity;
            horizontalRotation = Mathf.Repeat(horizontalRotation, 360.0f);

            verticalRotation -= lookInput.y * mouseSensitivity;
            verticalRotation = Mathf.Clamp(verticalRotation, mouseRange.x, mouseRange.y);

            camera.transform.rotation = Quaternion.Euler(verticalRotation, horizontalRotation, 0.0f);
        }

        private void GetInputs()
        {
            moveInput = firstPerson.Player.Move.ReadValue<Vector2>();
            lookInput = firstPerson.Player.Look.ReadValue<Vector2>();
        }
    }
}
