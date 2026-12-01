using Basler.Pylon;

namespace Bonsai.Pylon
{
    /// <summary>
    /// Represents a handle to the Basler camera being configured before acquisition starts.
    /// </summary>
    /// <remarks>
    /// The camera is owned by the capture operator, and is valid only for the duration of the
    /// configuration call that receives this handle.
    /// </remarks>
    public readonly ref struct PylonCameraHandle
    {
        readonly Camera camera;

        internal PylonCameraHandle(Camera camera)
        {
            this.camera = camera;
        }

        /// <summary>
        /// Gets the camera object referenced by this handle.
        /// </summary>
        /// <returns>The camera object for the camera being configured.</returns>
        public Camera GetCamera()
        {
            return camera;
        }
    }
}
