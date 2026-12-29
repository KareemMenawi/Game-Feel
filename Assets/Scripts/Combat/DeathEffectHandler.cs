using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Combat
{
    public class DeathEffectHandler : MonoBehaviour
    {
        private void OnEnable()
        {
            //Health.OnDeath += SpawnSplatterEffect;
            Health.OnDeath += SpawnDeathEffect;
            Bullet.OnHit += SpawnSplatterEffect;

        }
        private void OnDisable()
        {
          //  Health.OnDeath -= SpawnSplatterEffect;
            Health.OnDeath -= SpawnDeathEffect;
            Bullet.OnHit -= SpawnSplatterEffect;
        }

        private void SpawnSplatterEffect(Bullet sender)
        {
            //GameObject splatterPrafab = Instantiate(sender.SplatterEffect, sender.transform.position, Quaternion.identity);
            GameObject splatterPrefab  = GameManager.Instance.PoolManager.Get(sender.SplatterEffect, sender.transform.position, Quaternion.identity);
            splatterPrefab.transform.SetParent(this.transform);
        }

        private void SpawnDeathEffect(Health sender)
        {
            GameObject deathPrefab = Instantiate(sender.DeathEffect, sender.transform.position, Quaternion.identity);
            deathPrefab.transform.SetParent(this.transform);
        }
    }
}