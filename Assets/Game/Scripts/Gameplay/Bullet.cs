using Game.Scripts.Gameplay.Views;
using UnityEngine;

namespace Game.Scripts.Gameplay
{
    public class Bullet
    {
        public Bullet(BulletView bulletView)
        {
            Object.Destroy(bulletView.gameObject, bulletView.LifeTime);
        }
    }
}
