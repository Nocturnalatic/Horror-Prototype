using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    public enum STANCE
    {
        IDLE = 0,
        SNEAK,
        WALK,
        SPRINT
    }

    public GameObject soundAreaPrefab;
    public static PlayerControls instance;
    public float baseMoveSpeed = 8.0f;
    public float sprintSpeedMultiplier = 2.0f;
    public float sneakSpeedMultiplier = 0.5f;
    public float jumpHeight = 3.0f;
    public float mouseSensitivity = 100f;
    public float mouseSensMultiplier = 5;
    public float gravity = -9.81f;
    public float gravityMultiplier = 5f;
    private float createSoundDelay = 0f;
    public CharacterController controller;

    public Camera mainCamera;
    public GameObject postProcessVolume;
    Transform playerHead, mainCam;
    Vector3 moveDir, velocity;

    public STANCE currentStance = STANCE.IDLE;
    bool isSprinting, isGrounded, isSneaking = false;
    float x, z;
    float rotationX;
    [SerializeField]
    Light flashlight;

    [Header("Audio Files")]
    [SerializeField]
    List<AudioSource> footstepSounds;
    List<AudioSource> currentFootsteps;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //Lock mouse
        playerHead = transform.Find("Head");
        mainCam = Camera.main.transform;
        instance = this;
        currentFootsteps = new(footstepSounds);
    }

    private void FixedUpdate()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0) // if player is on the ground and is currently falling
        {
            velocity.y = -2f; // reset velocity
        }
    }

    public void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity * gravityMultiplier); // increase y velocity to jump
    }

    // Update is called once per frame
    void Update()
    {
        ProcessCamera();
        ProcessMovement();
        UpdateGravity();
    }

    void ProcessMovement()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            flashlight.enabled = !flashlight.enabled;
        }
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) // only allow player to jump when they are grounded
        {
            Jump();
        }

        x = Input.GetAxisRaw("Horizontal"); // get left right movement
        z = Input.GetAxisRaw("Vertical"); // get front back movement

        currentStance = STANCE.IDLE;
        //Checks if the player is moving,
        bool hasHorizontalInput = !Mathf.Approximately(x, 0f);
        bool hasVerticalInput = !Mathf.Approximately(z, 0f);
        bool isWalking = hasHorizontalInput || hasVerticalInput;

        if (Input.GetKey(KeyCode.LeftShift) && isWalking)
        {
            currentStance = STANCE.SPRINT;
            isSprinting = true;
            isSneaking = false;
        }
        else if (Input.GetKey(KeyCode.LeftControl) && isWalking)
        {
            currentStance = STANCE.SNEAK;
            isSneaking = true;
            isSprinting = false;
        }
        else
        {
            currentStance = STANCE.WALK;
            isSprinting = false;
            isSneaking = false;
        }
        moveDir = (transform.right * x + transform.forward * z).normalized; // movement vector normalized (so that diagonal speed won't be faster)
        if (controller.enabled)
        {
            float finalSpeed = baseMoveSpeed;
            if (isSprinting)
            {
                finalSpeed = baseMoveSpeed * sprintSpeedMultiplier;
            }
            else if (isSneaking)
            {
                finalSpeed = baseMoveSpeed * sneakSpeedMultiplier;
            }
            controller.Move(finalSpeed * Time.deltaTime * moveDir); // move player
        }

        if (isWalking && !isSneaking) //Create Sound Area
        {
            if (createSoundDelay > 0)
            {
                createSoundDelay -= Time.deltaTime;
            }
            else
            {
                if (currentFootsteps.Count == 0)
                {
                    currentFootsteps = new(footstepSounds);
                }
                currentFootsteps[0].volume = isSprinting ? 1 : 0.25f;
                currentFootsteps[0].Play();
                currentFootsteps.RemoveAt(0);
                GameObject self = Instantiate(soundAreaPrefab, transform.position, Quaternion.identity);
                SoundArea sa = self.GetComponent<SoundArea>();
                self.transform.localScale = Vector3.zero;
                sa.radius = isSprinting ? 90 : 20;
                sa.priority = isSprinting ? 4 : 1;
                sa.InitSound();
                createSoundDelay = isSprinting ? 0.25f : 0.8f;
            }
        }
        else
        {
            createSoundDelay = 0.25f;
        }
    }

    void ProcessCamera()
    {
        //Get Mouse Sens from settings
        mouseSensitivity = 50f; //Adapt settings later
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity * mouseSensMultiplier * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * mouseSensMultiplier * Time.deltaTime;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f); // locking camera vertical angle to -90 and 90 deg

        mainCam.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void UpdateGravity()
    {
        velocity.y += gravity * Time.deltaTime * gravityMultiplier * (Physics.gravity.magnitude / 9.81f); // update player velocity
        controller.Move(velocity * Time.deltaTime); // apply fall to player
    }

    public void Stagger(float duration, float strength)
    {
        StartCoroutine(StaggerPlayerSpeed(duration, strength));
    }

    IEnumerator StaggerPlayerSpeed(float duration, float strength)
    {
        float t = 0;
        float finalSpeed = baseMoveSpeed;
        float startSpeed = baseMoveSpeed * strength;
        float currentSpeed = startSpeed;

        while (t < duration)
        {
            currentSpeed = Mathf.Lerp(startSpeed, finalSpeed, t / duration);
            baseMoveSpeed = currentSpeed;
            t += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        baseMoveSpeed = finalSpeed;
    }
}
