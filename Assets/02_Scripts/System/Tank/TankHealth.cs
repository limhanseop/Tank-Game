using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace TankAttack
{
    public class TankHealth : MonoBehaviourPun, IDamageable
    {
        private TankData _tankData;
        private bool _isMine;
        private float _currHp;
        private Rigidbody _rb;
        
        private List<MeshRenderer> _renderers = new();
        
        public event Action<float> OnTakeDamage;
        public event Action OnDie;
        public event Action OnRespawn;

        public void Init(Tank tank)
        {
            _tankData = tank.TankData;
            _isMine   = tank.IsMine;
            _currHp = _tankData.maxHp;
            
            GetComponentsInChildren<MeshRenderer>(_renderers);
            _rb  = GetComponent<Rigidbody>();
            
            LoadHpProp();
        }

        private void SaveHpProp(float hp)
        {
            if(!_isMine) return;
            
            Hashtable hash = new Hashtable()
            {
                {"HP", hp}
            };
            PhotonNetwork.LocalPlayer.SetCustomProperties(hash);
        }

        private void LoadHpProp()
        {
            if (photonView.Owner.CustomProperties.TryGetValue("HP", out var hp))
            {
                _currHp = (float)hp;
            }
            else
            {
                _currHp = _tankData.maxHp;
            }
        }
        
        [PunRPC]
        public void TakeDamage(float damage, int actorNumber)
        {
            Debug.Log($"피격: {damage}");
            _currHp -= damage;
            
            OnTakeDamage?.Invoke(_currHp);

            if (_isMine)
            {
                SaveHpProp(_currHp);
                UIManager.Instance.SetLocalPlayerHp(_currHp, _tankData.maxHp);
            }

            if (_currHp <= 0.0f)
            {
                Die(actorNumber);
            }
        }

        private void Die(int actorNumber)
        {
            OnDie?.Invoke();
            
            Debug.Log($"사망 : {actorNumber}");
            SetTankVisible(false);
            
            StartCoroutine(Respawn());
        }

        private IEnumerator Respawn()
        {
            yield return new WaitForSeconds(_tankData.respawnTime);
            // Hp 초기화
            _currHp = _tankData.maxHp;

            if (_isMine)
            {
                SaveHpProp(_currHp);
                // 불규칙적인 위치 계산
                Vector2 circle = Random.insideUnitCircle * 100f;
                Vector3 pos = new Vector3(circle.x, 5.0f, circle.y);
                // 위치 이동
                transform.position = pos;
                
                _rb.position = new Vector3(circle.x, 5.0f, circle.y);
                _rb.linearVelocity = _rb.angularVelocity = Vector3.zero;
                
                UIManager.Instance.SetLocalPlayerHp(_currHp, _tankData.maxHp);
            }

            yield return new WaitForSeconds(2.0f);
            // Tank Visible 
            SetTankVisible(true);
            OnRespawn?.Invoke();
        }
        
        // 탱크의 랜더러를 활성화/비활성화 메서드
        private void SetTankVisible(bool visible)
        {
            foreach (var renderer in _renderers)
            {
                renderer.enabled = visible;
            }
        }

        private void OnDestroy()
        {
            SaveHpProp(_tankData.maxHp);
        }
    }
}
