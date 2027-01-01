using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class BulletBase: MonoBehaviour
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

    public void UpdateProperties(float speed, float damage)
    {
        _damage = damage;
        _moveSpeed = speed;
    }

    protected abstract void LastSequence();
    protected abstract void Move();
}
