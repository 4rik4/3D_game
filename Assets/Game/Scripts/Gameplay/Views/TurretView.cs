using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Gameplay.Views
{
    public class TurretView : MonoBehaviour
    {
        [field: SerializeField] public float Range { get; private set; } = 15f;//
        [field: SerializeField] public float RoationSpeed { get; private set; } = 1f;
        [field: SerializeField] public float ShootForce  { get; private set; } = 10f;//
        [field: SerializeField] public float CooldownTime  { get; private set; } = 0.5f;//
        [field: SerializeField] public BulletView Bullet {get; private set;}//
        
        private TurretShooter _turretShooter;
        private SphereCollider _trigger;

        public event Action<Collider> RangeTriggerEntered; 
        public event Action<Collider> RangeTriggerExited; 
        
        private void Awake()
        {
            LineRenderer line = GetComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.loop = true;
            line.positionCount = 64;

            for (int i = 0; i < 64; i++)
            {
                float angle = i * Mathf.PI * 2f / 64;
                line.SetPosition(i, transform.position + new Vector3(Mathf.Cos(angle) * Range, -0.5f, Mathf.Sin(angle) * Range));
            }
            
            _trigger = GetComponent<SphereCollider>(); 
            _trigger.radius = Range;
            _turretShooter = new TurretShooter(this);
        }

        private void OnTriggerEnter(Collider other)
        {
            RangeTriggerEntered?.Invoke(other);
        }
        private void OnTriggerExit(Collider other)
        {
            RangeTriggerExited?.Invoke(other);
        }
    }
}
