using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FightManager : Singleton<FightManager>
{
    public bool isFightOngoing;
    [SerializeField] private Slider HpSlider;
    [SerializeField] private Slider EnergySlider;
    private float playerDamage;

    [SerializeField] private TextMeshProUGUI EnemyNameText;
    [SerializeField] private Slider EnemyHpSlider;
    [SerializeField] private Slider EnemyEnergySlider;
    private float enemyDamage;

    [SerializeField] private float staminaConsumptionSpeed;
    [SerializeField] private GameObject FightScene;
    [SerializeField] private QteBehaviour qteBehaviour;
    [SerializeField] private Image fightAreaImage;
    [SerializeField] private Animator FightAreaAnimator;

    private int currentEnemyIndex;


    [SerializeField] private GameObject SuccessPanel;
    [SerializeField] private GameObject DefeatPanel;


    [SerializeField] private Sprite sumoIdleSprite;
    public void GoToNextFight()
    {
        var gameManager = GameManager.Instance;
        if (gameManager == null || gameManager.Enemies == null)
            return;

        if (gameManager.enemyIndex < 0 || gameManager.enemyIndex >= gameManager.Enemies.Count)
        {
            gameManager.EndGame();
            return;
        }

        var enemy = gameManager.Enemies[gameManager.enemyIndex];
        gameManager.enemyIndex++;
        FightManager.Instance.InitializeFight(enemy);
    }
    private void Update()
    {
        if (!isFightOngoing) return;

        EnergySlider.value -= Time.deltaTime * staminaConsumptionSpeed;
        EnemyEnergySlider.value -= Time.deltaTime * staminaConsumptionSpeed;

        if (EnergySlider.value <= 0)
        {
            EnergySlider.value = EnergySlider.maxValue;
            PlayAnimation(currentEnemyIndex.ToString() + "PlayerAttack");
            isFightOngoing = false;
        }
        else if (EnemyEnergySlider.value <= 0)
        {
            EnemyEnergySlider.value = EnemyEnergySlider.maxValue;
            PlayAnimation(currentEnemyIndex.ToString() + "EnemyAttack");
            isFightOngoing = false;
        }
    }
    public void OnAttackAnimFinished(bool isPlayerAttacked=false)
    {
        if (isPlayerAttacked)
            HpSlider.value -= enemyDamage;
        else
            EnemyHpSlider.value -= playerDamage;

        if (HpSlider.value <= 0)
        {
            PlayAnimation(currentEnemyIndex.ToString() + "Defeat");
        }
        else if (EnemyHpSlider.value <= 0)
        {
            PlayAnimation(currentEnemyIndex.ToString() + "Struggle");
            qteBehaviour.EnableQTE(enemyDamage, 1);
        }
        else
            isFightOngoing = true;
    }

    public void SetFightOver()
    {
        isFightOngoing = false;
        if (HpSlider.value > 0) SuccessPanel.SetActive(true);
        else DefeatPanel.SetActive(true);
    }
    public void ContinueButtonClicked()
    {
        FightScene.SetActive(false);
        if (HpSlider.value <= 0) GameManager.Instance.enemyIndex--;

        if ((GameManager.Instance.Enemies.Count - 1) < GameManager.Instance.enemyIndex) 
        {
            GameManager.Instance.EndGame();
            return;
        }

        RoomManager.Instance.ChangeRoom(0);
    }
    public void InitializeFight(Enemy enemy)
    {
        SuccessPanel.SetActive(false);
        DefeatPanel.SetActive(false);

        if (GameManager.Instance.enemyIndex == 2)
        {
            FightAreaAnimator.GetComponent<Image>().sprite = sumoIdleSprite;
        }
        currentEnemyIndex = GameManager.Instance.enemyIndex;
        FightAreaAnimator.SetFloat("EnemyIndex", currentEnemyIndex);
        HpSlider.maxValue = StatManager.Instance.Stamina;
        HpSlider.value = HpSlider.maxValue;
        EnergySlider.maxValue = 120 - StatManager.Instance.Agility;
        EnergySlider.value = EnergySlider.maxValue;
        playerDamage = StatManager.Instance.Power;

        EnemyNameText.text = enemy.Name;
        EnemyHpSlider.maxValue = enemy.Stamina;
        EnemyHpSlider.value = EnemyHpSlider.maxValue;
        EnemyEnergySlider.maxValue = 120 - enemy.Agility;
        EnemyEnergySlider.value = EnemyEnergySlider.maxValue;
        enemyDamage = enemy.Power;

        fightAreaImage.sprite = enemy.FightAreaSprite;
        isFightOngoing = true;
        FightScene.SetActive(true);
        RoomManager.Instance.SetAllButtonsInteractable();
        SoundManager.Instance.PlayMusic(enemy.FightAudioClipName);
    }
    public void PlayAnimation(string name, float transitionDuration = 0.0f)
    {
        FightAreaAnimator.CrossFade(name, transitionDuration, 0);
    }
}
