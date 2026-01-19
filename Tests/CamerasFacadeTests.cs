namespace LazySloth.Cameras.Tests
{
    using NSubstitute;
    using NUnit.Framework;
    using UnityEngine;

    [TestFixture]
    public class CamerasFacadeTests
    {
        private ICamerasSpawnService _spawnService;
        private CamerasFacade _camerasFacade;

        [SetUp]
        public void SetUp()
        {
            _spawnService = Substitute.For<ICamerasSpawnService>();
            _camerasFacade = new CamerasFacade(_spawnService);
        }

        [Test]
        public void CamerasCount_DelegatesToSpawnService()
        {
            // Arrange
            _spawnService.CamerasCount.Returns(5);

            // Act
            var count = _camerasFacade.CamerasCount;

            // Assert
            Assert.AreEqual(5, count);
        }

        [Test]
        public void TryGetMainCamera_DelegatesToSpawnService()
        {
            // Arrange
            var mockCamera = Substitute.For<ICamera>();
            ICamera cameraOutput;
            _spawnService.TryGetMainCamera(out cameraOutput)
                .Returns(x =>
                {
                    x[0] = mockCamera;
                    return true;
                });

            // Act
            var result = _camerasFacade.TryGetMainCamera(out var camera);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(mockCamera, camera);
        }

        [Test]
        public void SpawnCamera_DelegatesToSpawnService()
        {
            // Arrange
            var config = new CameraConfig("test", Vector3.zero, Vector3.zero);
            var mockCamera = Substitute.For<ICamera>();
            _spawnService.SpawnCamera(config).Returns(mockCamera);

            // Act
            var result = _camerasFacade.SpawnCamera(config);

            // Assert
            Assert.AreEqual(mockCamera, result);
            _spawnService.Received(1).SpawnCamera(config);
        }

        [Test]
        public void DespawnCamera_DelegatesToSpawnService()
        {
            // Arrange
            var mockCamera = Substitute.For<ICamera>();

            // Act
            _camerasFacade.DespawnCamera(mockCamera);

            // Assert
            _spawnService.Received(1).DespawnCamera(mockCamera);
        }
    }
}