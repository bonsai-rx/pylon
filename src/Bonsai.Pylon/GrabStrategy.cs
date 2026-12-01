namespace Bonsai.Pylon
{
    /// <summary>
    /// Specifies the order in which grabbed images are delivered.
    /// </summary>
    public enum GrabStrategy
    {
        /// <summary>
        /// Specifies that images are delivered in their order of arrival.
        /// </summary>
        OneByOne,

        /// <summary>
        /// Specifies that only the latest grabbed images are delivered, and older images
        /// are skipped when the application does not retrieve them in time.
        /// </summary>
        LatestImages
    }
}
