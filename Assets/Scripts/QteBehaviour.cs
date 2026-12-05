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
        if (QteObject == null || QteSlider == null || sliderMaxValue <= 0f)
            return;

        QteObject.SetActive(true);
        QteSlider.maxValue = sliderMaxValue;
        QteSlider.value = sliderMaxValue / 2;
        passiveDecreaseRate = tickDecreaseValue;
        isQTEEnabled = true;
    }
    public void QteButtonClick()
    {
        if (!isQTEEnabled || QteSlider == null)
            return;

        var statManager = StatManager.Instance;
        if (statManager == null || statManager.Power <= 0f)
            return;

        QteSlider.value += 100f / statManager.Power;
    }
    private void Update()
    {
        if (!isQTEEnabled || QteSlider == null) return;

        if (QteSlider.value >= QteSlider.maxValue)
        {
            isQTEEnabled = false;
            QteObject.SetActive(false);
            FightManager.Instance.PlayAnimation(GameManager.Instance.enemyIndex.ToString() + "Success");
            return;
        }

        QteSlider.value = Mathf.Max(0f, QteSlider.value - passiveDecreaseRate * Time.deltaTime);
        if (QteSlider.value <= 0f)
        {
            isQTEEnabled = false;
            QteObject.SetActive(false);
            FightManager.Instance.PlayAnimation(GameManager.Instance.enemyIndex.ToString() + "Idle");
            FightManager.Instance.isFightOngoing = true;
        }
    }   
}
