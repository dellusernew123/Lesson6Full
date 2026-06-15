using UnityEngine;

public class ExplosionParticle : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particlePrefab;

    public void ActivateParticle(Vector3 position)
    {
        ParticleSystem particleSystem = Instantiate(_particlePrefab, position, Quaternion.identity);
        particleSystem.Play();
    }
}
