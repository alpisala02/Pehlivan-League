using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : Singleton<RoomManager>
{
    public List<Button> RoomButtons;
    public List<GameObject> Rooms;

    [SerializeField] private Image WorldImage;
    [SerializeField] private List<Sprite> WorldSprites;
    [SerializeField] private Image EnemyPortraitImage;
    [SerializeField] private TextMeshProUGUI EnemyNameText;
    [SerializeField] private Slider EnemyStaminaSlider;
    [SerializeField] private Slider EnemyPowerSlider;
    [SerializeField] private Slider EnemyAgilitySlider;

    private void Start()
    {
        ChangeRoom(0);
    }
    public void ChangeRoom(int i)
    {
        var button = RoomButtons[i];
        SetAllButtonsInteractable();
        button.interactable = false;
        Rooms[i].SetActive(true);

        if (i == (Rooms.Count - 1)) 
        {
            var enemy = GameManager.Instance.Enemies[GameManager.Instance.enemyIndex];
            EnemyNameText.text = enemy.Name;
            WorldImage.sprite = WorldSprites[GameManager.Instance.enemyIndex];
            EnemyPortraitImage.sprite = enemy.PortraitSprite;
            EnemyStaminaSlider.value = enemy.Stamina;
            EnemyPowerSlider.value = enemy.Power;
            EnemyAgilitySlider.value = enemy.Agility;
        }
    }
    public void SetAllButtonsInteractable()
    {
        Rooms.ForEach(x => x.SetActive(false));
        foreach (Button button in RoomButtons)
        {
            button.interactable = true;
        }
    }
}
