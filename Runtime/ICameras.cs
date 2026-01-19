namespace LazySloth.Cameras
{
    public interface ICameras
    {
        ICamera SpawnCamera(CameraConfig config);
        void DespawnCamera(ICamera camera);
        bool TryGetMainCamera(out ICamera camera);
    }
}