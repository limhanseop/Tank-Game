using UnityEngine;

public class Cannon : MonoBehaviour
{
    private TankData _tankData;
    private int _actorNumber;
    private bool _hasHit;

    public void Init(TankData tankData, int actorNumber)
    {
        _tankData = tankData;
        _actorNumber = actorNumber;
    }

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && _tankData != null)
        {
            rb.AddRelativeForce(Vector3.forward * _tankData.cannonForce);
        }

        Destroy(gameObject, 5f);
    }

    private void OnCollisionEnter(Collision coll)
    {
        if (_hasHit) return;
        _hasHit = true;

        // 충돌체가 자식 오브젝트여도 부모 탱크의 피격 컴포넌트를 찾는다.
        IDamageable damageable = coll.collider.GetComponentInParent<IDamageable>();
        if (damageable != null && _tankData != null)
        {
            damageable.TakeDamage(_tankData.cannonDamage, _actorNumber);
        }

        if (_tankData != null && _tankData.explosionPrefab != null && coll.contactCount > 0)
        {
            GameObject effect = Instantiate(
                _tankData.explosionPrefab,
                coll.GetContact(0).point,
                Quaternion.identity
            );
            Destroy(effect, 5f);
        }

        // 피해를 받지 않는 지형이나 오브젝트에 부딪혀도 포탄은 제거한다.
        Destroy(gameObject);
    }
}