using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Views;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller<GameplayInstaller>
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private CharacterView _characterPrefab;
    [SerializeField] private TriggerView _trigger;
    
    private Transform _holdPoint;

    public override void InstallBindings()
    {
        BindCharacterView();
        BindCharacterMover();
        BindHoldPoint();
        BindTriggerView();
        BindBoxDeliveryService();
        BindGlassWallService();
        BindTurretView();
        BindTurretShooter();
       
    }

    private void BindTurretShooter()
    {
        Container.BindInterfacesAndSelfTo<TurretShooter>().AsSingle();
    }

    private void BindTurretView()
    {
        Container.Bind<TurretView>()
                 .FromComponentInHierarchy()
                 .AsSingle();
    }

    private void BindCharacterView()
    {
        Container
            .Bind<CharacterView>()
            .FromComponentInNewPrefab(_characterPrefab)
            .UnderTransform(_spawnPoint)
            .AsSingle()
            .NonLazy();
    }

    private void BindCharacterMover()
    {
        Container
            .BindInterfacesAndSelfTo<CharacterMover>()
            .AsSingle()
            .NonLazy();
    }

    private void BindHoldPoint()
    {
        Container
        .BindInterfacesAndSelfTo<PlayerHandService>()
        .AsSingle()
        .NonLazy();
    }

    private void BindTriggerView()
    {
        Container
           .Bind<TriggerView>()
           .FromInstance(_trigger)
           .AsSingle()
           .NonLazy();
    }

    private void BindBoxDeliveryService()
    {
        Container
        .BindInterfacesAndSelfTo<BoxDeliveryService>()
        .AsSingle()
        .NonLazy();
    }

    private void BindGlassWallService()
    {
        Container
       .BindInterfacesAndSelfTo<GlassWallService>()
       .AsSingle()
       .NonLazy();
    }
}