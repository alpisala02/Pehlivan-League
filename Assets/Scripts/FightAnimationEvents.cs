using UnityEngine;

public class FightAnimationEvents : MonoBehaviour
{

    public void DamagePlayer()
    {
        FightManager.Instance.OnAttackAnimFinished(true);
    }
    public void DamageEnemy()
    {
        FightManager.Instance.OnAttackAnimFinished(false);
    }
    public void Defeat()
    {
        FightManager.Instance.SetFightOver();
    }
    public void Success()
    {
        FightManager.Instance.SetFightOver();
    }
}
