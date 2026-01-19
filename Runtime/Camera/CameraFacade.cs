namespace LazySloth.Cameras
{
    using ZenjectTools;
    using UnityEngine;
    using UnityEngine.Rendering.Universal;
    using View;
    using Zenject;

    public interface ICamera
    {
        CameraConfig Config { get; }
        Ray ScreenPointToRay(Vector2 screenPoint);

        string Id => Config.Id;
        ICameraPresenter GetPresenter();
        void SetRenderType(CameraRenderType renderType);
        void AddToStack(ICamera camera);
        Vector2 WorldToViewportPoint(Vector2 worldPosition);
    }

    public interface ICameraFactory : IFactory
    {
        ICamera CreateCamera(CameraConfig config);
    }

    public class CameraFacade : Kernel, ICamera
    {
        public class Factory : KernelFactory<CameraConfig, CameraFacade>, ICameraFactory
        {
            protected Factory(DiContainer container) : base(container) { }

            public ICamera CreateCamera(CameraConfig config)
            {
                var camera = base.Create(config);
                camera.Camera.gameObject.name = config.Id;
                return camera;
            }
        }

        private readonly CamerasSettings _settings;
        private readonly ICameraPresenter _presenter;
        public CameraConfig Config { get; }

        public virtual Camera Camera => _presenter.Camera;

        public CameraFacade(
            CameraConfig config,
            ICameraPresenter presenter,
            CamerasSettings settings
        )
        {
            Config = config;
            _presenter = presenter;
            _settings = settings;
        }

        public virtual Ray ScreenPointToRay(Vector2 screenPoint)
        {
            if (Camera != null)
            {
                return Camera.ScreenPointToRay(screenPoint);
            }

            var origin = _settings.MainCameraConfig.Position;
            var direction = -origin.normalized;
            var ray = new Ray(origin, direction);
            return ray;
        }

        public virtual ICameraPresenter GetPresenter() => _presenter;

        public virtual void SetRenderType(CameraRenderType renderType) => _presenter.SetRenderType(renderType);

        public virtual void AddToStack(ICamera camera) => _presenter.AddToStack(camera);
        public Vector2 WorldToViewportPoint(Vector2 worldPosition)
        {
            return _presenter.WorldToViewportPoint(worldPosition);
        }
    }
}