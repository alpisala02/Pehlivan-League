using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Enemies/Create New Enemy")]    
public class Enemy : ScriptableObject
{
    public string Name;
    public int Stamina;
    public int Power;
    public int Agility;
    public Sprite PortraitSprite;
    public Sprite FightAreaSprite;
    public AudioClipName FightAudioClipName;
}
