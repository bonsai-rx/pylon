using OpenCV.Net;

namespace Bonsai.Pylon
{
    /// <summary>
    /// Represents a data object containing a decoded image frame and the chunk data
    /// which contains additional information about the image.
    /// </summary>
    public class PylonDataFrame
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PylonDataFrame"/> class
        /// with the specified image frame and chunk data.
        /// </summary>
        /// <param name="image">The decoded image frame.</param>
        /// <param name="chunkData">
        /// The chunk data which contains additional information about the image.
        /// </param>
        public PylonDataFrame(IplImage image, PylonChunkData chunkData)
        {
            Image = image;
            ChunkData = chunkData;
        }

        /// <summary>
        /// Gets the decoded image frame.
        /// </summary>
        public IplImage Image { get; private set; }

        /// <summary>
        /// Gets the chunk data which contains additional information about the image.
        /// </summary>
        public PylonChunkData ChunkData { get; private set; }
    }
}
