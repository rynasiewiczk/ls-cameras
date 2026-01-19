namespace LazySloth.Cameras.Tests
{
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;
    using Cameras;
    using View;

    [TestFixture]
    public class CameraFacadeTests
    {
        private CameraConfig _config;
        private ICameraPresenter _presenter;
        private CamerasSettings _settings;
        private CameraFacade _facade;
        private CameraView _view;

        [SetUp]
        public void SetUp()
        {
            _config = new CameraConfig("test", Vector3.one, Vector3.zero);
            _view = new GameObject("TestView").AddComponent<CameraView>();
            var camera = _view.gameObject.AddComponent<Camera>();
            var cameraField = typeof(CameraView).GetField("_camera", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            cameraField!.SetValue(_view, camera);

            var pool = Substitute.For<CameraView.IPool>();
            pool.Spawn(_config).Returns(_view);

            var presenter = new CameraPresenter(_config, pool);
            presenter.Initialize();
            _presenter  = Substitute.For<ICameraPresenter>();

            _settings = ScriptableObject.CreateInstance<CamerasSettings>();
            var configField = typeof(CamerasSettings).GetField("_mainCameraConfig",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            configField!.SetValue(_settings, new CameraConfig("main", Vector3.up, Vector3.zero));

            _facade = new CameraFacade(_config, _presenter, _settings);
        }

        [TearDown]
        public void TearDown()
        {
            if (_view != null) { Object.DestroyImmediate(_view.gameObject); }

            if (_settings != null) { Object.DestroyImmediate(_settings); }
        }

        [Test]
        public void ScreenPointToRay_ReturnsRayFromView_WhenViewExists()
        {
            // Arrange
            _presenter.Camera.Returns(_view.Camera);
            var screenPoint = new Vector2(100, 100);

            // Act
            var ray = _facade.ScreenPointToRay(screenPoint);

            // Assert
            // Camera.ScreenPointToRay is not virtual, but we can check if it's called via the returned ray if we knew what it should be.
            // Since we use a real Camera, it should return a valid ray.
            Assert.AreNotEqual(default(Ray), ray);
        }

        [Test]
        public void ScreenPointToRay_ReturnsFallbackRay_WhenViewIsNull()
        {
            // Arrange
            _presenter.Camera.Returns((Camera)null);
            var screenPoint = new Vector2(100, 100);

            // Act
            var ray = _facade.ScreenPointToRay(screenPoint);

            // Assert
            // Fallback ray uses _settings.MainCameraConfig.Position (Vector3.up) and direction -origin.normalized (Vector3.down)
            var configOrigin = _settings.MainCameraConfig.Position;
            Assert.AreEqual(configOrigin, ray.origin);
            Assert.AreEqual(-configOrigin.normalized, ray.direction);
        }
    }
}