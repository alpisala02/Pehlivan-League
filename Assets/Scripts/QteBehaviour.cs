using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class QteBehaviour : MonoBehaviour
{
    public GameObject QteObject;
    public Slider QteSlider;
    private float passiveDecreaseRate;
    private bool isQTEEnabled;
    public void EnableQTE(float sliderMaxValue, float tickDecreaseValue)
    {
        QteObject.SetActive(true);
        QteSlider.maxValue = sliderMaxValue;
        QteSlider.value = sliderMaxValue / 2;
        passiveDecreaseRate = tickDecreaseValue;
        isQTEEnabled = true;
    }
    public void QteButtonClick()
    {
        QteSlider.value += (100 / StatManager.Instance.Power);
    }
    private void Update()
    {
        if (!isQTEEnabled) return;

        if (QteSlider.value == QteSlider.maxValue)
        {
            isQTEEnabled = false;
            QteObject.SetActive(false);
            FightManager.Instance.PlayAnimation(GameManager.Instance.enemyIndex.ToString() + "Success");
        }
        if (QteSlider.value <= 0)
        {
            isQTEEnabled = false;
            QteObject.SetActive(false);
            FightManager.Instance.PlayAnimation(GameManager.Instance.enemyIndex.ToString() + "Idle");
            FightManager.Instance.isFightOngoing = true;
        }
        QteSlider.value -= passiveDecreaseRate * Time.deltaTime;
    }   
}
