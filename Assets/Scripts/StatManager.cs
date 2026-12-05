using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class StatManager : Singleton<StatManager>
{
    public float Stamina = 50; // Max 200
    public float Power = 10; //MAX 50
    public float Agility = 10; // Max 100

    public Slider StaminaSlider;
    public Slider PowerSlider;
    public Slider AgilitySlider;

    InputAction staminaCheat;
    InputAction powerCheat;
    InputAction agilityCheat;
    private void Start()
    {
        staminaCheat = InputSystem.actions.FindAction("CheatStamina");
        powerCheat = InputSystem.actions.FindAction("CheatPower");
        agilityCheat = InputSystem.actions.FindAction("CheatAgility");
        Stamina = 50;
        Power = 10;
        Agility = 10;
        SetStatSliders();
    }
    private void Update()
    {
        if (staminaCheat != null && staminaCheat.WasPressedThisFrame())
        {
            IncreaseStat(Stat_Type.Stamina,10);
        }
        if (powerCheat != null && powerCheat.WasPressedThisFrame())
        {
            IncreaseStat(Stat_Type.Power, 10);
        }
        if (agilityCheat != null && agilityCheat.WasPressedThisFrame())
        {
            IncreaseStat(Stat_Type.Agility, 10);
        }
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
                Stamina = Mathf.Min(Stamina, 200);
                break;
            case Stat_Type.Power:
                Power += value;
                Power = Mathf.Min(Power, 50);
                break;
            case Stat_Type.Agility:
                Agility += value;
                Agility = Mathf.Min(Agility, 100);
                break;
        }
        SetStatSliders();
    }
}
