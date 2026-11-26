using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleRagdoll : MonoBehaviour
{
    public Animator animator;               // the Animator on PlayerArmature
    public MonoBehaviour playerController;  // the ThirdPersonController script
    public float fallHeight = 3f;           // fall further than this = ragdoll
    public float momentum;
    public Transform cameraRoot;  // Drag in cameraRoot
    public Transform hips;  // Drag in the "spine" bone
    public AudioClip hurtSound;   // drag in the hurt audio clip ("UHH!" sound)
    Vector3 cameraRootStart;

    CharacterController controller;
    Rigidbody[] bodies;
    Collider[] colliders;
    bool isRagdoll;
    bool wasGrounded = true;
    float highestY;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        bodies = GetComponentsInChildren<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
        cameraRootStart = cameraRoot.localPosition;  // Remember where the camera target usually sits
        SetRagdoll(false);
    }

    void Update()
    {
        // R turns the ragdoll on and off
        if (Keyboard.current.rKey.wasPressedThisFrame)
            SetRagdoll(!isRagdoll);

        if (isRagdoll) return;

        // Fall check
        bool grounded = controller.isGrounded;

        if (!grounded)
            highestY = Mathf.Max(highestY, transform.position.y);   // remember the highest point in the air

        if (!wasGrounded && grounded)                                // just landed
        {
            float fallDistance = highestY - transform.position.y;
            if (fallDistance > fallHeight)
                SetRagdoll(true);
        }

        if (grounded)
            highestY = transform.position.y;

        wasGrounded = grounded;
    }

    void LateUpdate()
    {
        if (isRagdoll)
            cameraRoot.position = hips.position;  // Camera target follows the ragdolled body!
    }

    void SetRagdoll(bool on)
    {
        if (!on && isRagdoll)   // getting up: move him to where his body landed
        transform.position = new Vector3(hips.position.x, transform.position.y, hips.position.z);

        isRagdoll = on;

        if (on && hurtSound != null)
            AudioSource.PlayClipAtPoint(hurtSound, hips.position);  // Play the hurt sound where the body is

        Vector3 velocity = controller.velocity;

        foreach (Rigidbody rb in bodies)
        {
             rb.isKinematic = !on;  // physics only moves the bones when ragdolled
            if (on)
                rb.linearVelocity = velocity * momentum; //carry the running and jumping speed into the fall
        }

        foreach (Collider col in colliders)
            if (col != controller)
                col.enabled = on;         // bone colliders off while walking, on while ragdolled

        animator.enabled = !on;     // stop the animations
        playerController.enabled = !on;     // stop player movement
        controller.enabled = !on;       // stop the capsule

        wasGrounded = true;
        highestY = transform.position.y;

        if (!on)
            cameraRoot.localPosition = cameraRootStart; // back to defaault position when the character gets up / resets.
    }
}
