using Basler.Pylon;

namespace Bonsai.Pylon
{
    /// <summary>
    /// Represents the chunk data containing additional information about an image
    /// acquired from a Basler camera.
    /// </summary>
    /// <remarks>
    /// The set of chunk fields available depends on the camera model and its chunk
    /// configuration. Reading a field the camera does not provide throws an exception.
    /// </remarks>
    public class PylonChunkData
    {
        readonly IGrabResult grabResult;

        internal PylonChunkData(IGrabResult grabResult)
        {
            this.grabResult = grabResult;
        }

        /// <summary>
        /// Gets the sequential identifier of the acquired image frame.
        /// </summary>
        public long FrameID => grabResult.ChunkData[PLChunkData.ChunkFrameID].GetValue();

        /// <summary>
        /// Gets the value of the frame counter at the time the image frame was acquired.
        /// </summary>
        public long FrameCounter => grabResult.ChunkData[PLChunkData.ChunkFramecounter].GetValue();

        /// <summary>
        /// Gets the value of the selected counter at the time the image frame was acquired.
        /// </summary>
        public long CounterValue => grabResult.ChunkData[PLChunkData.ChunkCounterValue].GetValue();

        /// <summary>
        /// Gets the timestamp at which the image frame was acquired.
        /// </summary>
        public long Timestamp => grabResult.ChunkData[PLChunkData.ChunkTimestamp].GetValue();

        /// <summary>
        /// Gets the exposure time used to acquire the image frame, in microseconds.
        /// </summary>
        public double ExposureTime => grabResult.ChunkData[PLChunkData.ChunkExposureTime].GetValue();

        /// <summary>
        /// Gets the gain applied when acquiring the image frame.
        /// </summary>
        public double Gain => grabResult.ChunkData[PLChunkData.ChunkGain].GetValue();

        /// <summary>
        /// Gets the status of all the input and output lines at the time the image frame was acquired.
        /// </summary>
        public long LineStatusAll => grabResult.ChunkData[PLChunkData.ChunkLineStatusAll].GetValue();
    }
}
