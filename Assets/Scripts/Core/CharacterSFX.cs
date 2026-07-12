using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CharacterSFX : MonoBehaviour
{
    private AudioSource audioSource;

    [Header("Audio Clips")]
    public AudioClip levelUpSFX;
    public AudioClip attackSFX;
    public AudioClip hurtSFX;
    public AudioClip dieSFX;
    public AudioClip jumpSFX;
    public AudioClip footstepSFX;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    public void PlayLevelUp()
    {
        if (levelUpSFX != null) audioSource.PlayOneShot(levelUpSFX);
    }

    public void PlayAttack()
    {
        if (attackSFX != null) audioSource.PlayOneShot(attackSFX);
    }

    public void PlayHurt()
    {
        if (hurtSFX != null) audioSource.PlayOneShot(hurtSFX);
    }

    public void PlayDie()
    {
        if (dieSFX != null) audioSource.PlayOneShot(dieSFX);
    }

    public void PlayJump()
    {
        if (jumpSFX != null) audioSource.PlayOneShot(jumpSFX);
    }

    public void PlayFootstep()
    {
        if (footstepSFX != null) audioSource.PlayOneShot(footstepSFX);
    }
}
