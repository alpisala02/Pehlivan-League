using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TrainingBehaviour : MonoBehaviour
{
    public Stat_Type StatType;
    public float StatIncreasePerTick;


    public float AnimationRate;
    public List<Sprite> Sprites;

    private Image img;
    private float rate;
    private int spriteIndex;
    private int maxSpriteIndex;

    public float Interval;
    private float intervalRate;

    [NonSerialized] public UnityEvent OnAnimationIsOver = new();

    [SerializeField] private AudioClipName trainingMusic;
    [SerializeField] private ParticleSystem particleSystemPrefab;
    [SerializeField] private Vector3 particleSystemSpawnLocation;
    void Start()
    {
        img = GetComponent<Image>();
        spriteIndex = 0;
        maxSpriteIndex = Sprites.Count - 1;
    }
    private void OnEnable()
    {
        SoundManager.Instance.PlayMusic(trainingMusic);
    }
    void Update()
    {
        OnTick();
    }
    public void OnTick()
    {
        if (intervalRate < Interval)
        {
            intervalRate += Time.deltaTime;
            return;
        }

        rate += Time.deltaTime;
        if (rate > AnimationRate)
        {
            rate = 0;
            spriteIndex++;
            if (spriteIndex > maxSpriteIndex)
            {
                intervalRate = 0;
                spriteIndex = 0;
                img.sprite = Sprites[spriteIndex];
                OnAnimOver();
            }
            else 
                img.sprite = Sprites[spriteIndex];
        }
    }
    public void OnClick()
    {
        if (spriteIndex >= (maxSpriteIndex / 2)) 
        {
            spriteIndex = 0;
            img.sprite = Sprites[0];
        }
        else
        {
            spriteIndex = (maxSpriteIndex / 2);
            img.sprite = Sprites[spriteIndex];
        }
        rate = 0;
        OnAnimOver();
    }
    private void OnAnimOver()
    {
        if (particleSystemPrefab != null)
        {
            var particle = Instantiate(particleSystemPrefab, transform);
            var particleTransform = particle.GetComponent<RectTransform>();
            if (particleTransform != null)
                particleTransform.anchoredPosition = particleSystemSpawnLocation;

            particle.Play();
        }

        StatManager.Instance.IncreaseStat(StatType, StatIncreasePerTick);
        OnAnimationIsOver.Invoke();
    }
}
public enum Stat_Type
{
    Stamina,
    Power,
    Agility
}