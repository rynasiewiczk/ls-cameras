namespace LazySloth.Cameras
{
    using Sirenix.OdinInspector;
    using UnityEngine;

    [CreateAssetMenu(menuName = "_Project/Settings/Cameras", fileName = "CamerasSettings")]
    public class CamerasSettings : ScriptableObject
    {
        [SerializeField, Required] private CameraConfig _mainCameraConfig;

        public CameraConfig MainCameraConfig => _mainCameraConfig;
    }
}