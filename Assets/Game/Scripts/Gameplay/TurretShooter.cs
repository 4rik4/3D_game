using Game.Scripts.Gameplay.Views;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay
{
    public class TurretShooter : ITickable
    {
        private TurretView _turretView;
        private Transform _target = null;
        private float _cooldownTime = 0f;
        
        public TurretShooter(TurretView turretView)
        {
            _turretView = turretView;
            _turretView.RangeTriggerEntered += Triggered;
            _turretView.RangeTriggerExited += Exited;
            
        }

        private void Exited(Collider obj)
        {
            if (_target != null && obj.transform == _target)
            {
                 _target = null;
            }
        }

        private void Triggered(Collider obj)
        {
            
            if (obj.TryGetComponent(out CharacterView character))
                _target = character.transform;
        }

        public void Tick()
        {
            if (_cooldownTime > 0f)
                _cooldownTime -= Time.deltaTime;
            
            if (_target == null) return;
            _turretView.transform.forward = Vector3.Lerp(
                _turretView.transform.forward,
                _target.position - _turretView.transform.position,
                _turretView.RoationSpeed * Time.deltaTime);
            
            if (_cooldownTime <= 0f)
            {
                OnShoot();
                _cooldownTime = _turretView.CooldownTime;
            }
        }

        private void OnShoot()
        {
            Vector3 spawnPos = _turretView.transform.position + _turretView.transform.forward;
            BulletView bullet = Object.Instantiate(_turretView.Bullet, spawnPos, _turretView.transform.rotation);
            bullet.Rigidbody.AddForce(bullet.transform.forward * _turretView.ShootForce, ForceMode.Impulse);
        }
    }
}