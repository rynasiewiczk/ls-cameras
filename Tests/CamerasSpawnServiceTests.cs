namespace LazySloth.Cameras.Tests
{
    using NUnit.Framework;
    using UnityEngine;
    using Cameras;
    using Logger;

    [TestFixture]
    public class CamerasSpawnServiceTests
    {
        private ICameraFactory _mockFactory;
        private CamerasSpawnService _spawnService;

        [SetUp]
        public void SetUp()
        {
            _mockFactory = new MockCameraFacade.MockCameraFactory();
            _spawnService = new CamerasSpawnService(_mockFactory, new LoggerFacade());
        }

        [Test]
        public void SpawnCamera_CreatesAndAddsCamera()
        {
            // Arrange
            var config = new CameraConfig("test", Vector3.zero, Vector3.zero);
            Assert.AreEqual(_spawnService.CamerasCount, 0);

            // Act
            var spawnCamera = _spawnService.SpawnCamera(config);

            // Assert
            Assert.AreEqual(_spawnService.CamerasCount, 1);
            Assert.IsTrue(_spawnService.TryGetMainCamera(out var mainCamera));
            Assert.AreEqual(mainCamera, spawnCamera);
            Assert.AreEqual(mainCamera.Config, config);
        }

        [Test]
        public void DespawnCamera_RemovesCamera()
        {
            // Arrange
            var config = new CameraConfig("test", Vector3.zero, Vector3.zero);
            Assert.AreEqual(_spawnService.CamerasCount, 0);

            var spawnCamera = _spawnService.SpawnCamera(config);
            Assert.AreEqual(_spawnService.CamerasCount, 1);

            _spawnService.DespawnCamera(spawnCamera);

            Assert.AreEqual(_spawnService.CamerasCount, 0);
        }
    }
}