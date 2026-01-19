namespace LazySloth.Cameras
{
    using Zenject;

    public class SpawnMainCameraSystem : IInitializable
    {
        private readonly CamerasSettings _settings;
        private readonly CamerasSpawnService _spawnService;

        public SpawnMainCameraSystem(CamerasSettings settings, CamerasSpawnService spawnService)
        {
            _settings = settings;
            _spawnService = spawnService;
        }

        public void Initialize()
        {
            _spawnService.SpawnCamera(_settings.MainCameraConfig);
        }
    }
}