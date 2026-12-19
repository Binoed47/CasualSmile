using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string masterVolumeParam = "MasterVolume";

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;

    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip critClip;
    [SerializeField] private AudioClip breakClip;
    [SerializeField] private AudioClip upgradeClip;

    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.12f;
    [SerializeField] private float hitVolumeScale = 0.8f;
    [SerializeField] private float critVolumeScale = 0.45f;
    [SerializeField] private float breakVolumeScale = 0.85f;
    [SerializeField] private float upgradeVolumeScale = 0.75f;

    [SerializeField] private ClickerController clicker;
    [SerializeField] private UpgradeManager upgrades;
    [SerializeField] private ShardManager shardManager;

    private void OnEnable()
    {
        clicker.OnEmojiHit += HandleEmojiHit;
        clicker.OnEmojiBroken += HandleEmojiBroken;
        upgrades.OnUpgradePurchased += PlayUpgradeSound;
        shardManager.OnShopPurchased += PlayUpgradeSound;
    }

    private void OnDisable()
    {
        clicker.OnEmojiHit -= HandleEmojiHit;
        clicker.OnEmojiBroken -= HandleEmojiBroken;
        upgrades.OnUpgradePurchased -= PlayUpgradeSound;
        shardManager.OnShopPurchased -= PlayUpgradeSound;
    }

    public void SetMasterVolume(float linearValue)
    {
        float db = Mathf.Log10(Mathf.Clamp(linearValue, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(masterVolumeParam, db);
    }

    private void HandleEmojiHit(int damage, bool isCrit)
    {
        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(isCrit ? critClip : hitClip, isCrit ? critVolumeScale : hitVolumeScale);
    }

    private void HandleEmojiBroken()
    {
        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(breakClip, breakVolumeScale);
    }

    private void PlayUpgradeSound()
    {
        uiSource.pitch = Random.Range(0.98f, 1.04f);
        uiSource.PlayOneShot(upgradeClip, upgradeVolumeScale);
    }
}
