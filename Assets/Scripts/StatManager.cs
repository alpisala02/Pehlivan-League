using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.UI;

public class StatManager : Singleton<StatManager>
{
    public float Stamina = 50;
    public float Power = 10;
    public float Agility = 10;

    public Slider StaminaSlider;
    public Slider PowerSlider;
    public Slider AgilitySlider;
    private void Start()
    {
        Stamina = 50;
        Power = 10;
        Agility = 10;
        SetStatSliders();
    }
    public void SetStatSliders()
    {
        StaminaSlider.value = Stamina;
        PowerSlider.value = Power;
        AgilitySlider.value = Agility;
    }
    public void IncreaseStat(Stat_Type statType, float value)
    {
        switch (statType)
        {
            case Stat_Type.Stamina:
                Stamina += value;
                break;
            case Stat_Type.Power:
                Power += value;
                break;
            case Stat_Type.Agility:
                Agility += value;
                break;
            default:
                break;
        }
        SetStatSliders();
    }
}
