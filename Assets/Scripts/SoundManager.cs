using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioClip[] _audioClips;
    public AudioSource MusicSource, SfxSource;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        MusicSource.volume = 0.3f;
        SfxSource.volume = 0.5f;
    }
    public void PlayMusic(AudioClipName clip)
    {
        if (MusicSource != null && TryGetClip(clip, out var audioClip))
        {
            MusicSource.clip = audioClip;
            MusicSource.Play();
        }
    }
    public void PlaySfx(AudioClipName clip)
    {
        if (SfxSource != null && TryGetClip(clip, out var audioClip))
            SfxSource.PlayOneShot(audioClip);
    }

    private bool TryGetClip(AudioClipName clip, out AudioClip audioClip)
    {
        var index = (int)clip - 1;
        if (clip == AudioClipName.None || _audioClips == null || index < 0 || index >= _audioClips.Length)
        {
            audioClip = null;
            return false;
        }

        audioClip = _audioClips[index];
        return audioClip != null;
    }

}
public enum AudioClipName
{
    None=0,
    MainMenu=1,
    Tent,
    Mountain,
    Forest,
    Map,
    Turkey,
    Japan
}
