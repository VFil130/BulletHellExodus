using UnityEngine;

public class VampireBlade : Melee
{
    [SerializeField] private float lifeStealPercent = 0.3f;

    protected override void Punch(Enemy enemy)
    {
        float finalDamage = CritHit(currentDamage, 0.2f);
        enemy.TakePhysDamage(finalDamage);

        if (parentAbility.abilityOwner != null)
        {
            float healAmount = finalDamage * lifeStealPercent;
            parentAbility.abilityOwner.Heal(healAmount);
        }
    }
}