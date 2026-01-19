namespace LazySloth.Cameras.View
{
    using Cameras;
    using DG.Tweening;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using UnityEngine.Rendering.Universal;
    using Zenject;

    public class CameraView : MonoBehaviour
    {
        [SerializeField, Required] private Camera _camera;
        private readonly RaycastHit[] _raycastHits = new RaycastHit[10];

        public Camera Camera => _camera;

        private void Setup(CameraConfig config)
        {
            transform.position = config.Position;
            transform.eulerAngles = config.EulerAngles;
        }
        
        public Tween DoMove(Vector2 position, float duration, Ease ease)
        {
            var targetPosition = new Vector3(position.x, position.y, _camera.transform.position.z);
            return _camera.transform.DOMove(targetPosition, duration).SetEase(ease);
        }

        public void SetPosition(Vector2 position) => _camera.transform.position = new Vector3(position.x, position.y, _camera.transform.position.z);

        public Vector2 WorldToScreenPoint(Vector3 point) => _camera.WorldToScreenPoint(point);

        public Vector3 ScreenToWorldPoint(Vector3 point) => _camera.ScreenToWorldPoint(point);

        public int RaycastHits(Vector2 screenPosition, out RaycastHit[] hits)
        {
            var ray = Camera.ScreenPointToRay(screenPosition);
            var hitsCount = Physics.RaycastNonAlloc(ray, _raycastHits);
            hits = _raycastHits;
            return hitsCount;
        }

        public  void SetRenderType(CameraRenderType renderType)
        {
            var cameraData = _camera.GetUniversalAdditionalCameraData();
            cameraData.renderType = renderType;
        }

        public void AddToStack(Camera cam)
        {
            var baseCameraData = _camera.GetUniversalAdditionalCameraData();
            baseCameraData.cameraStack.Add(cam);
        }

        public interface IPool : IMemoryPool
        {
            void Despawn(CameraView item);
            CameraView Spawn(CameraConfig param);
        }

        public class Pool : MonoMemoryPool<CameraConfig, CameraView>, IPool
        {
            protected override void Reinitialize(CameraConfig config, CameraView item) => item.Setup(config);
        }
    }
}