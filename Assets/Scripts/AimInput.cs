using UnityEngine;

public class AimInput : MonoBehaviour
{
    public Animator animator;          // the Animator on PlayerArmature
    public StarterAssets.StarterAssetsInputs input;         // the template's input script
    public AudioClip gunSound;          // drag in the magazine/reload sound

    void Update()
    {
        animator.SetBool("Aiming", input.aim);
    }

    // Called by an Animation Event on the Aiming clip
    public void OnGunReady()
    {
        if (gunSound != null)
            AudioSource.PlayClipAtPoint(gunSound, transform.position);
    }
}