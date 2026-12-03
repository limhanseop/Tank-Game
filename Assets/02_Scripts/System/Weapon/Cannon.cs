using Photon.Pun;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    private TankData _tankData;
    private int _actorNumber;
    private bool _isMine;

    public void Init(TankData tankData, int actorNumber, bool isMine)
    {
        _tankData = tankData;
        _actorNumber = actorNumber;
        _isMine = isMine;
    }
    
    private void Start()
    {
        GetComponent<Rigidbody>().AddRelativeForce(Vector3.forward * _tankData.cannonForce);
        Destroy(gameObject, 5f);
    }

    private void OnCollisionEnter(Collision coll)
    {
        // coll.gameObject.GetComponent<IDamageable>()?.TakeDamage(_tankData.cannonDamage, _actorNumber);

        if (coll.gameObject.CompareTag(TagNames.tank))
        {
            var targetPV = coll.gameObject.GetComponent<PhotonView>();
            if (targetPV != null && _isMine)
            {
                targetPV.RPC("TakeDamage", RpcTarget.AllViaServer, _tankData.cannonDamage, _actorNumber);
            }
        }
        
        // if (coll.gameObject.TryGetComponent<IDamageable>(out var damageable))
        // {
        //     damageable.TakeDamage(_tankData.cannonDamage);
        // }
        
        
        var effect = Instantiate(_tankData.explosionPrefab, coll.contacts[0].point, Quaternion.identity);
        Destroy(effect, 5f);
        Destroy(gameObject);
    }
}