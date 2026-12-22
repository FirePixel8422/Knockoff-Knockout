using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip hitAudioClip;
    [SerializeField] private AudioClip punchAudioClip;
    [SerializeField] private AudioClip kickAudioClip;
    [SerializeField] private AudioClip blockAudioClip;

    [Header("Pitch Range")]
    [SerializeField] private FloatRange hitPitchRange;
    [SerializeField] private FloatRange punchPitchRange;
    [SerializeField] private FloatRange kickPitchRange;
    [SerializeField] private FloatRange blockPitchRange;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        AudioManager.HitSFX += OnHitSFX;
        AudioManager.PunchSFX += OnPunchSFX;
        AudioManager.KickSFX += OnKickSFX;
        AudioManager.BlockSFX += OnBlockSFX;
    }

    [InspectorButton]
    private void OnHitSFX()
    {
        audioSource.PlayOneShot(hitAudioClip, EzRandom.Range(hitPitchRange));
    }
    [InspectorButton]
    private void OnPunchSFX()
    {
        audioSource.PlayOneShot(punchAudioClip, EzRandom.Range(punchPitchRange));
    }
    [InspectorButton]
    private void OnKickSFX()
    {

        audioSource.PlayOneShot(kickAudioClip, EzRandom.Range(kickPitchRange));
    }
    [InspectorButton]
    private void OnBlockSFX()
    {
        audioSource.PlayOneShot(blockAudioClip, EzRandom.Range(blockPitchRange));
    }
    private void OnDestroy()
    {
        AudioManager.HitSFX -= OnHitSFX;
        AudioManager.PunchSFX -= OnPunchSFX;
        AudioManager.KickSFX -= OnKickSFX;
        AudioManager.BlockSFX -= OnBlockSFX;
    }
}
