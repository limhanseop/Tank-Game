using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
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
            _isMine = tank.IsMine;
            _currHp = _tankData.maxHp;

            GetComponentsInChildren<MeshRenderer>(_renderers);
            _rb = GetComponent<Rigidbody>();

            LoadHpProp();
        }

        private void SaveHpProp(float hp)
        {
            if (!_isMine) return;

            Hashtable hash = new Hashtable()
            {
                { "HP", hp }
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
            var attacker = PhotonNetwork.CurrentRoom != null
                ? PhotonNetwork.CurrentRoom.GetPlayer(actorNumber)
                : null;

            if (_isMine && attacker != null && GameManager.Instance != null)
            {
                string msg = $"[<color=#0000ff>{photonView.Owner.NickName}</color>]님이 " +
                             $"[<color=#ff0000>{attacker.NickName}</color>]에게 파괴되었습니다.";
                GameManager.Instance.SendMessageByRPC(msg);
            }

            OnDie?.Invoke();
            SetTankVisible(false);
            StartCoroutine(Respawn());
        }

        private IEnumerator Respawn()
        {
            yield return new WaitForSeconds(_tankData.respawnTime);
            _currHp = _tankData.maxHp;

            if (_isMine)
            {
                SaveHpProp(_currHp);

                Vector2 circle = Random.insideUnitCircle * 100f;
                Vector3 pos = new Vector3(circle.x, 5.0f, circle.y);
                transform.position = pos;

                _rb.position = pos;
                _rb.linearVelocity = _rb.angularVelocity = Vector3.zero;

                UIManager.Instance.SetLocalPlayerHp(_currHp, _tankData.maxHp);
            }

            yield return new WaitForSeconds(2.0f);
            SetTankVisible(true);
            OnRespawn?.Invoke();
        }

        private void SetTankVisible(bool visible)
        {
            foreach (var renderer in _renderers)
            {
                renderer.enabled = visible;
            }
        }

        private void OnDestroy()
        {
            if (_tankData != null)
            {
                SaveHpProp(_tankData.maxHp);
            }
        }
    }
}