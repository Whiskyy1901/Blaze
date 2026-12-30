using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class Bullet: MonoBehaviour
{
    [SerializeField] protected float _damage = 1f;
    [SerializeField] protected float _moveSpeed = 5f;
    [SerializeField] protected LayerMask _damageLayer;
    [SerializeField] protected int _maxPierceCount = 1;
    private int _currentPierceCount = 0;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_currentPierceCount >= _maxPierceCount)
            return;
        if (other.gameObject.layer == _damageLayer)
        {
            if(other.gameObject.TryGetComponent(out HealthBase healthBase))
            {
                healthBase.Damage(_damage);
                _currentPierceCount++;
            }
        }
        if (_currentPierceCount >= _maxPierceCount)
            LastSequence();
    }

    protected abstract void LastSequence();
    protected abstract void Move();
}
