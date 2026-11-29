using UnityEngine;

public class MagicLifestealArea : AreaEffect
{
    [SerializeField] private float power = 1f;
    [SerializeField] private float healInterval = 1f;

    private Character player;
    private float healTimer;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.GetComponent<Character>();
        }
    }

    public override void DoEffect(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null && !enemy.IsDead)
            {
                MDamage(enemy);
            }
        }
    }

    public override void TimedEffect()
    {
        healTimer += Time.deltaTime;
        if (healTimer < healInterval) return;
        healTimer = 0f;

        if (player == null) return;
        if (Vector2.Distance(player.transform.position, transform.position) > transform.localScale.x * 0.5f) return;

        player.Heal(currentDamage * 0.05f * power);
    }
}
