using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : Singleton<RoomManager>
{
    public List<Button> RoomButtons;
    public List<GameObject> Rooms;

    public void ChangeRoom (int i)
    {
        var button = RoomButtons[i];
        SetAllButtonsInteractable();
        button.interactable = false;
        Rooms.ForEach(x => x.SetActive(false));
        Rooms[i].SetActive(true);
    }
    public void SetAllButtonsInteractable()
    {
        foreach (Button button in RoomButtons)
        {
            button.interactable = true;
        }
    }
}
