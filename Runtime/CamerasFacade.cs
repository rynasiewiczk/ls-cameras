namespace LazySloth.Cameras
{
    using Zenject;

    public class CamerasFacade : Kernel, ICameras
    {
        private readonly ICamerasSpawnService _spawnService;

        public int CamerasCount => _spawnService.CamerasCount;

        public bool TryGetMainCamera(out ICamera camera) => _spawnService.TryGetMainCamera(out camera);

        public CamerasFacade(ICamerasSpawnService spawnService)
        {
            _spawnService = spawnService;
        }

        public ICamera SpawnCamera(CameraConfig config) => _spawnService.SpawnCamera(config);

        public void DespawnCamera(ICamera camera) => _spawnService.DespawnCamera(camera);
    }
}