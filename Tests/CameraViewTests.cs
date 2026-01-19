namespace LazySloth.Cameras.Tests
{
    using NUnit.Framework;
    using UnityEngine;
    using View;
    using Cameras;

    [TestFixture]
    public class CameraViewTests
    {
        private CameraView _view;
        private Camera _camera;

        [SetUp]
        public void SetUp()
        {
            _view = new GameObject("TestCamera").AddComponent<CameraView>();
            _camera = _view.gameObject.AddComponent<Camera>();
            var cameraField = typeof(CameraView).GetField("_camera", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            cameraField!.SetValue(_view, _camera);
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
        public void SetPosition_UpdatesTransform()
        {
            // Arrange
            var position = new Vector2(10, 20);
            var expectedZ = _camera.transform.position.z;

            // Act
            _view.SetPosition(position);

            // Assert
            Assert.AreEqual(new Vector3(position.x, position.y, expectedZ), _camera.transform.position);
        }

        [Test]
        public void Setup_SetsPositionAndRotation()
        {
            // Arrange
            var config = new CameraConfig("test", new Vector3(1, 2, 3), new Vector3(10, 20, 30));

            // Act
            // Setup is private, we can use reflection or test it through Pool if we wanted, 
            // but for simplicity let's use reflection here.
            var setupMethod = typeof(CameraView).GetMethod("Setup", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            setupMethod!.Invoke(_view, new object[] { config });

            // Assert
            Assert.AreEqual(config.Position, _view.transform.position);
            Assert.AreEqual(Mathf.RoundToInt(config.EulerAngles.x), Mathf.RoundToInt(_view.transform.eulerAngles.x));
            Assert.AreEqual(Mathf.RoundToInt(config.EulerAngles.y), Mathf.RoundToInt(_view.transform.eulerAngles.y));
            Assert.AreEqual(Mathf.RoundToInt(config.EulerAngles.z), Mathf.RoundToInt(_view.transform.eulerAngles.z));

        }
    }
}