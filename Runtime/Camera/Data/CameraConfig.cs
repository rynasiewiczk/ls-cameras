namespace LazySloth.Cameras
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class CameraConfig
    {
        [SerializeField, Required] private string _id;
        [SerializeField, Required] private Vector3 _position;
        [SerializeField, Required] private Vector3 _eulerAngles;

        public string Id => _id;
        public Vector3 Position => _position;
        public Vector3 EulerAngles => _eulerAngles;

        public CameraConfig(string id, Vector3 position, Vector3 eulerAngles)
        {
            _id = id;
            _position = position;
            _eulerAngles = eulerAngles;
        }
    }
}