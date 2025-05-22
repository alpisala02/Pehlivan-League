using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void QuitGame()
    {
        Application.Quit();
    }


    public void SetAudioVolumes()
    {
        SoundManager.Instance.MusicSource.volume = musicSlider.value;
        SoundManager.Instance.SfxSource.volume = sfxSlider.value;
    }
}
