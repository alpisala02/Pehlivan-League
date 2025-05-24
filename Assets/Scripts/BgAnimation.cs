using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BgAnimation : MonoBehaviour
{
    private float rate;
    private int spriteIndex;
    public float AnimationRate;
    public List<Sprite> Sprites;
    private Image img;
    void Start()
    {
        img = GetComponent<Image>();
        spriteIndex = Sprites.Count;
    }
    private void Update()
    {
        AlwaysOnTick();
    }
    public void AlwaysOnTick()
    {
        rate += Time.deltaTime;
        if (rate > AnimationRate)
        {
            rate = 0;
            spriteIndex++;
            if (spriteIndex >= Sprites.Count)
            {
                spriteIndex = 0;
            }
            img.sprite = Sprites[spriteIndex];
        }
    }
}
