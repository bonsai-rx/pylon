using System;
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
    /// Chunk fields can only be read during the notification that emits the image, and
    /// reading a field afterwards throws an exception. The capture operator releases the
    /// chunk data when the notification returns.
    /// </remarks>
    public class PylonChunkData : IDisposable
    {
        const string ReleasedMessage =
            "The chunk data of this image can only be read during the notification that emits the image. " +
            "Select the chunk fields before any operator that buffers or delays images.";

        readonly int threadId;
        IGrabResult grabResult;

        internal PylonChunkData(IGrabResult grabResult)
        {
            threadId = Environment.CurrentManagedThreadId;
            this.grabResult = grabResult;
        }

        void IDisposable.Dispose()
        {
            grabResult = null;
        }

        long GetValue(IntegerName name)
        {
            return GetGrabResult().ChunkData[name].GetValue();
        }

        double GetValue(FloatName name)
        {
            return GetGrabResult().ChunkData[name].GetValue();
        }

        IGrabResult GetGrabResult()
        {
            if (Environment.CurrentManagedThreadId != threadId || grabResult == null)
            {
                throw new InvalidOperationException(ReleasedMessage);
            }

            return grabResult;
        }

        /// <summary>
        /// Gets the sequential identifier of the acquired image frame.
        /// </summary>
        public long FrameID => GetValue(PLChunkData.ChunkFrameID);

        /// <summary>
        /// Gets the value of the frame counter at the time the image frame was acquired.
        /// </summary>
        public long FrameCounter => GetValue(PLChunkData.ChunkFramecounter);

        /// <summary>
        /// Gets the value of the selected counter at the time the image frame was acquired.
        /// </summary>
        public long CounterValue => GetValue(PLChunkData.ChunkCounterValue);

        /// <summary>
        /// Gets the timestamp at which the image frame was acquired.
        /// </summary>
        public long Timestamp => GetValue(PLChunkData.ChunkTimestamp);

        /// <summary>
        /// Gets the exposure time used to acquire the image frame, in microseconds.
        /// </summary>
        public double ExposureTime => GetValue(PLChunkData.ChunkExposureTime);

        /// <summary>
        /// Gets the gain applied when acquiring the image frame.
        /// </summary>
        public double Gain => GetValue(PLChunkData.ChunkGain);

        /// <summary>
        /// Gets the status of all the input and output lines at the time the image frame was acquired.
        /// </summary>
        public long LineStatusAll => GetValue(PLChunkData.ChunkLineStatusAll);
    }
}
