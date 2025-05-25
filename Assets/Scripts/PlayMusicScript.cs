using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class PlayMusicScript:MonoBehaviour
{
    [SerializeField] private AudioClipName AudioClipName;
    private void OnEnable()
    {
        SoundManager.Instance.PlayMusic(AudioClipName);
    }
}