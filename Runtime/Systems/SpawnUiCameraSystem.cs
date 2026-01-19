namespace LazySloth.Cameras
{
    using System;
    using UnityEngine;
    using UnityEngine.Rendering.Universal;
    using Zenject;
    using Object = UnityEngine.Object;

    public class SpawnUiCameraSystem : IInitializable, IDisposable
    {
        private readonly CamerasSettings _settings;
        private readonly CamerasSpawnService _spawnService;

        public SpawnUiCameraSystem(CamerasSettings settings, CamerasSpawnService spawnService)
        {
            _settings = settings;
            _spawnService = spawnService;
        }

        public void Initialize()
        {
            var mainCamera = _spawnService.MainCamera;
            if (mainCamera != null)
            {
                SpawnUiCamera();
                return;
            }

            _spawnService.OnCameraSpawned.Subscribe(TrySpawnUiCamera);
        }

        public void Dispose()
        {
            _spawnService.OnCameraSpawned.Unsubscribe(TrySpawnUiCamera, true);
        }

        private void TrySpawnUiCamera(ICamera camera)
        {
            if (camera.Id != CamerasConstants.MainCameraId) { return; }

            _spawnService.OnCameraSpawned.Unsubscribe(TrySpawnUiCamera);

            SpawnUiCamera();
        }

        private void SpawnUiCamera()
        {
            if (!_spawnService.TryGetMainCamera(out var mainCamera)) { return; }

            var uiCamera = _spawnService.SpawnCamera(new CameraConfig("Ui", Vector3.zero, Vector3.zero));
            uiCamera.SetRenderType(CameraRenderType.Overlay);
            mainCamera.AddToStack(uiCamera);

            var uiTransform = uiCamera.GetPresenter().Camera.transform;
            uiTransform.SetParent(mainCamera.GetPresenter().Camera.transform, false);
            Object.Destroy(uiTransform.GetComponent<AudioListener>());
        }
    }
}