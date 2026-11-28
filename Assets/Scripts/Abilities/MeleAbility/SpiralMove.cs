using UnityEngine;

public class SpiralMove : RotateAroundPlayer
{
    public float multiplyer = 0.1f;
    public override void DoMove()
    {
        base.DoMove();
        MoveAwayFromPlayer(multiplyer);
    }
    protected override void Punch(Enemy enemy)
    {
        enemy.TakeMageDamage(currentDamage);
    }
}
