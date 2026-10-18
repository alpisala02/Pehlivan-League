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
        if (clip == AudioClipName.None) return;
        Debug.Log((int)clip);
        MusicSource.clip = _audioClips[(int)clip-1];
        MusicSource.Play();
    }
    public void PlaySfx(AudioClipName clip)
    {
        if (clip != AudioClipName.None)
            SfxSource.PlayOneShot(_audioClips[(int)clip]);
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
