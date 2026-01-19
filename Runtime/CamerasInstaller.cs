namespace LazySloth.Cameras
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class CamerasInstaller
    {
        [SerializeField, Required] private CamerasSettings _settings;
        [SerializeField, Required] private CameraInstaller _cameraInstaller;

        public void Install(DiContainer container)
        {
            container.Bind<CamerasFacade>().AsSingle().NonLazy();
            container.BindInstance(_settings).AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<CamerasSpawnService>().AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<SpawnMainCameraSystem>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<SpawnUiCameraSystem>().AsSingle().NonLazy();

            container.BindFactoryCustomInterface<CameraConfig, CameraFacade, CameraFacade.Factory, ICameraFactory>()
                .FromSubContainerResolve()
                .ByMethod((subcontainer, config) => _cameraInstaller.Install(subcontainer, config))
                .AsSingle().NonLazy();
        }
    }
}