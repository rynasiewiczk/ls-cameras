namespace LazySloth.Cameras
{
    using System.Collections.Generic;
    using System.Linq;
    using Logger;
    using Observable;

    public interface ICamerasSpawnService
    {
        int CamerasCount { get; }
        ICamera SpawnCamera(CameraConfig config);
        void DespawnCamera(ICamera camera);
        bool TryGetMainCamera(out ICamera camera);
        IObservableEvent<ICamera> OnCameraSpawned { get; }
    }

    public class CamerasSpawnService : ICamerasSpawnService
    {
        private readonly ICameraFactory _factory;
        private readonly List<ICamera> _cameras = new();
        private readonly ILogger _logger;

        private readonly ObservableEvent<ICamera> _onCameraSpawned = new();
        public ICamera MainCamera { get; private set; }

        public int CamerasCount => _cameras.Count;
        public IObservableEvent<ICamera> OnCameraSpawned => _onCameraSpawned;

        public CamerasSpawnService(ICameraFactory factory, ILogger logger)
        {
            _factory = factory;
            _logger = logger;
        }

        public ICamera SpawnCamera(CameraConfig config)
        {
            var camera = _factory.CreateCamera(config);
            _cameras.Add(camera);

            if (config.Id == CamerasConstants.MainCameraId)
            {
                MainCamera = camera;
            }

            _onCameraSpawned.Fire(camera);
            return camera;
        }

        public void DespawnCamera(ICamera camera)
        {
            if (!_cameras.Contains(camera))
            {
                _logger.LogWarning($"Camera {camera.Config.Id} is not on the list");
                return;
            }

            _cameras.Remove(camera);
        }

        public bool TryGetMainCamera(out ICamera camera)
        {
            if (_cameras.Count == 0)
            {
                camera = null;
                return false;
            }

            camera = _cameras.First();
            return true;
        }
    }
}