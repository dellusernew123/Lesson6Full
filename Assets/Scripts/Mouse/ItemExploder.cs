using UnityEngine;

public class ItemExploder
{
    private ExplosionParticle _explosionParticle;

    public ItemExploder(ExplosionParticle explosionParticle)
    {
        _explosionParticle = explosionParticle;
    }

    public void Explode(Vector3 position, float radius)
    {
        _explosionParticle.ActivateParticle(position);

        Collider[] targets = Physics.OverlapSphere(position, radius);

        foreach (Collider target in targets)
        {
            if (target.TryGetComponent(out IExplodable item))
                item.MakeExplosionForce(position);
        }
    }
}
