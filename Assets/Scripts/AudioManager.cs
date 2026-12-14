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

    [Header("Pitch Variation")]
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.12f;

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
        sfxSource.PlayOneShot(clip);
    }

    private void HandleEmojiBroken()
    {
        if (sfxSource == null || breakClip == null) return;

        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(breakClip);
    }

    private void PlayUpgradeSound()
    {
        if (uiSource == null || upgradeClip == null) return;

        uiSource.pitch = 1f;
        uiSource.PlayOneShot(upgradeClip);
    }
}
