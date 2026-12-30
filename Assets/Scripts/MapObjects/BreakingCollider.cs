using Mirror;
using UnityEngine;

public class BreakingCollider : MonoBehaviour
{
    public SpikeBall spikeBall;
    private NetworkIdentity _networkIdentity;

    private void Start()
    {
        _networkIdentity = spikeBall.netIdentity;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerSM player))
        {
            if (!player.isLocalPlayer) return;
            if (ReferenceEquals(player.gameObject, spikeBall.IgnorePlayer)) return;

            player.TakeDamage(DamageType.Destruction);
            return;
        }

        if (!spikeBall.isOwned) return;

        if (!collision.TryGetComponent(out Destructible destructible))
        {
            if (!collision.TryGetComponent(out IDamageable damageable)) return;

            damageable.TakeDamage(DamageType.Destruction);
        }
        else
        {
            destructible.TakeDestructionDamage(_networkIdentity);
        }
    }
}
