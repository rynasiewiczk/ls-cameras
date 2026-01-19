namespace LazySloth.Cameras.View
{
    using System;
    using Cameras;
    using UnityEngine;
    using UnityEngine.Rendering.Universal;
    using Zenject;

    public interface ICameraPresenter
    {
        Camera Camera { get; }
        void SetRenderType(CameraRenderType renderType);
        void AddToStack(ICamera cam);
        Vector2 WorldToViewportPoint(Vector2 worldPosition);
    }

    public class CameraPresenter : IInitializable, IDisposable, ICameraPresenter
    {
        private readonly CameraConfig _config;
        private readonly CameraView.IPool _pool;

        private CameraView _view;

        public Camera Camera => _view.Camera;
        
        public CameraPresenter(CameraConfig config, CameraView.IPool pool)
        {
            _config = config;
            _pool = pool;
        }

        public void Initialize() => _view = _pool.Spawn(_config);

        public void Dispose() => _pool.Despawn(_view);

        public void SetRenderType(CameraRenderType renderType) => _view.SetRenderType(renderType);

        public void AddToStack(ICamera cam)
        {
            var unityCamera = cam.GetPresenter().Camera;
            _view.AddToStack(unityCamera);
        }

        public Vector2 WorldToViewportPoint(Vector2 worldPosition) => Camera.WorldToViewportPoint(worldPosition);
    }
}