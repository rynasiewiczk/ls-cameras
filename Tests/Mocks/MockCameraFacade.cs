namespace LazySloth.Cameras.Tests
{
    using Cameras;
    using View;
    using UnityEngine;
    using UnityEngine.Rendering.Universal;

    public class MockCameraFacade : ICamera
    {
        public class MockCameraFactory : ICameraFactory
        {
            public ICamera CreateCamera(CameraConfig config) => new MockCameraFacade(config);
        }

        public CameraConfig Config { get; }

        public MockCameraFacade(CameraConfig config)
        {
            Config = config;
        }

        public Ray ScreenPointToRay(Vector2 screenPoint) => new(screenPoint, Vector2.one);

        public ICameraPresenter GetPresenter() => new CameraPresenter(Config, new CameraView.Pool());

        public void AddToStack(ICamera camera)
        {
            //do nothing
        }

        public Vector2 WorldToViewportPoint(Vector2 worldPosition) => Vector2.zero;

        public void SetRenderType(CameraRenderType renderType)
        {
            //do nothing
        }
    }
}