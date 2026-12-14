using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [Header("Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string masterVolumeParam = "MasterVolume";

    [Header("Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;

    [Header("Clips")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip critClip;
    [SerializeField] private AudioClip breakClip;
    [SerializeField] private AudioClip upgradeClip;

    [Header("Pitch & Volume")]
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.12f;
    [SerializeField] private float hitVolumeScale = 0.8f;
    [SerializeField] private float critVolumeScale = 0.45f;
    [SerializeField] private float breakVolumeScale = 0.85f;
    [SerializeField] private float upgradeVolumeScale = 0.75f;

    [Header("References")]
    [SerializeField] private ClickerController clicker;
    [SerializeField] private UpgradeManager upgrades;
    [SerializeField] private ShardManager shardManager;

    private void OnEnable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit += HandleEmojiHit;
            clicker.OnEmojiBroken += HandleEmojiBroken;
        }

        if (upgrades != null)
        {
            upgrades.OnUpgradePurchased += PlayUpgradeSound;
        }

        if (shardManager != null)
        {
            shardManager.OnShopPurchased += PlayUpgradeSound;
        }
    }

    private void OnDisable()
    {
        if (clicker != null)
        {
            clicker.OnEmojiHit -= HandleEmojiHit;
            clicker.OnEmojiBroken -= HandleEmojiBroken;
        }

        if (upgrades != null)
        {
            upgrades.OnUpgradePurchased -= PlayUpgradeSound;
        }

        if (shardManager != null)
        {
            shardManager.OnShopPurchased -= PlayUpgradeSound;
        }
    }

    public void SetMasterVolume(float linearValue)
    {
        if (audioMixer == null) return;
        float db = Mathf.Log10(Mathf.Clamp(linearValue, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(masterVolumeParam, db);
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        if (sfxSource == null) return;

        AudioClip clip = isCrit && critClip != null ? critClip : hitClip;
        if (clip == null) return;

        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        float volumeScale = isCrit && critClip != null ? critVolumeScale : hitVolumeScale;
        sfxSource.PlayOneShot(clip, volumeScale);
    }

    private void HandleEmojiBroken()
    {
        if (sfxSource == null || breakClip == null) return;

        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(breakClip, breakVolumeScale);
    }

    private void PlayUpgradeSound()
    {
        if (uiSource == null || upgradeClip == null) return;

        uiSource.pitch = Random.Range(0.98f, 1.04f);
        uiSource.PlayOneShot(upgradeClip, upgradeVolumeScale);
    }
}
