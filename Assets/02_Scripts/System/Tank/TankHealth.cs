using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace TankAttack
{
    public class TankHealth : MonoBehaviourPun, IDamageable
    {
        private TankData _tankData;
        private bool _isMine;
        private float _currHp;

        private List<MeshRenderer> _renderers = new();
        private Collider[] _colliders;
        private bool _isDead;

        public void Init(Tank tank)
        {
            _tankData = tank.TankData;
            _isMine = tank.IsMine;
            _currHp = _tankData.maxHp;

            GetComponentsInChildren<MeshRenderer>(_renderers);
            _colliders = GetComponentsInChildren<Collider>();
        }

        public void TakeDamage(float damage, int actorNumber)
        {
            // 체력은 해당 탱크의 소유 클라이언트에서만 계산한다.
            if (!_isMine || _isDead || damage <= 0f) return;

            Debug.Log($"피격: {damage}");
            _currHp = Mathf.Max(0f, _currHp - damage);

            if (_currHp <= 0f)
            {
                Die(actorNumber);
            }
        }

        private void Die(int actorNumber)
        {
            if (_isDead) return;

            _isDead = true;
            Debug.Log($"사망 : {actorNumber}");

            // 사망 상태를 모든 클라이언트에 전달한다.
            photonView.RPC(nameof(SetDeadState), RpcTarget.All);
            StartCoroutine(Respawn());
        }

        [PunRPC]
        private void SetDeadState()
        {
            _isDead = true;
            SetTankVisible(false);
            SetTankCollidersEnabled(false);
        }

        private IEnumerator Respawn()
        {
            yield return new WaitForSeconds(_tankData.respawnTime);

            Vector3 pos = new Vector3(
                Random.Range(-100f, 100f),
                5f,
                Random.Range(-100f, 100f)
            );

            _currHp = _tankData.maxHp;

            // 새 위치와 충돌체 복구를 모든 클라이언트에 전달한다.
            photonView.RPC(nameof(SetRespawnState), RpcTarget.All, pos);
            
            yield return new WaitForSeconds(2f);

            photonView.RPC(nameof(SetTankVisible), RpcTarget.All, true);
        }

        [PunRPC]
        private void SetRespawnState(Vector3 position)
        {
            transform.position = position;
            _isDead = false;
            SetTankCollidersEnabled(true);
            SetTankVisible(false);
        }

        [PunRPC]
        private void SetTankVisible(bool visible)
        {
            foreach (MeshRenderer renderer in _renderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = visible;
                }
            }
        }

        private void SetTankCollidersEnabled(bool enabled)
        {
            foreach (Collider col in _colliders)
            {
                if (col != null)
                {
                    col.enabled = enabled;
                }
            }
        }
    }
}