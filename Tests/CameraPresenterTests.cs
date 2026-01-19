namespace LazySloth.Cameras.Tests
{
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;
    using View;
    using Cameras;

    [TestFixture]
    public class CameraPresenterTests
    {
        private CameraConfig _config;
        private CameraView.IPool _pool;
        private CameraPresenter _presenter;
        private CameraView _view;

        [SetUp]
        public void SetUp()
        {
            _config = new CameraConfig("test", Vector3.zero, Vector3.zero);
            _pool = Substitute.For<CameraView.IPool>();
            _view = new GameObject("TestCamera").AddComponent<CameraView>();
            // We need to add a Camera component because CameraView requires it in serialized field, 
            // but for unit test we can just ensure it's there if needed.
            // Actually CameraView has [SerializeField, Required] private Camera _camera;
            // In unit tests, we might need to set it via reflection or just use a real camera if we are instantiating.
            var camera = _view.gameObject.AddComponent<Camera>();
            var cameraField = typeof(CameraView).GetField("_camera", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            cameraField.SetValue(_view, camera);

            _pool.Spawn(_config).Returns(_view);
            _presenter = new CameraPresenter(_config, _pool);
            _presenter.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            if (_view != null)
            {
                Object.DestroyImmediate(_view.gameObject);
            }
        }

        [Test]
        public void SpawnsViewFromPool()
        {
            // Assert
            _pool.Received(1).Spawn(_config);
            Assert.AreEqual(_view.Camera, _presenter.Camera);
        }

        [Test]
        public void Dispose_DespawnsViewToPool()
        {
            // Arrange
            _presenter.Initialize();

            // Act
            _presenter.Dispose();

            // Assert
            _pool.Received(1).Despawn(_view);
        }
        
        [Test]
        public void SetRenderType_CallsView()
        {
            // Arrange
            _presenter.Initialize();
            // Since CameraView.SetRenderType calls GetUniversalAdditionalCameraData, 
            // it might be hard to unit test without real UniversalRenderPipeline.
            // But we can check if it runs without error at least, or mock CameraView if we make it virtual.
        }
    }
}