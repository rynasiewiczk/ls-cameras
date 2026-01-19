namespace LazySloth.Cameras
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using View;
    using Zenject;

    [Serializable]
    public class CameraInstaller
    {
        [SerializeField, Required] private CameraView _cameraViewPrefab;
        [SerializeField, Required] private Transform _camerasContainer;

        public void Install(DiContainer container, CameraConfig config)
        {
            container.Bind<CameraFacade>().AsSingle().NonLazy();
            container.BindInstance(config).AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<CameraPresenter>().AsSingle().NonLazy();

            container.BindMemoryPoolCustomInterface<CameraView, CameraView.Pool, CameraView.IPool>()
                .WithInitialSize(1)
                .FromComponentInNewPrefab(_cameraViewPrefab)
                .UnderTransform(_camerasContainer)
                .AsSingle().NonLazy();
        }
    }
}