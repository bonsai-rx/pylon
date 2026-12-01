using Basler.Pylon;
using OpenCV.Net;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Bonsai.Pylon
{
    /// <summary>
    /// Represents an operator that acquires a sequence of images from a Basler camera using the
    /// pylon software.
    /// </summary>
    [XmlType(Namespace = Constants.XmlNamespace)]
    [Description("Acquires a sequence of images from a Basler camera using the pylon software.")]
    public class PylonCapture : Source<PylonDataFrame>
    {
        readonly object captureLock = new object();

        /// <summary>
        /// Gets or sets the serial number of the camera from which to acquire images.
        /// </summary>
        [TypeConverter(typeof(SerialNumberConverter))]
        [Description("The serial number of the camera from which to acquire images.")]
        public string SerialNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the file containing the camera configuration parameters.
        /// </summary>
        [FileNameFilter("Pylon Feature Stream (*.pfs)|*.pfs|All Files (*.*)|*.*")]
        [Editor("Bonsai.Design.OpenFileNameEditor, Bonsai.Design", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
        [Description("The name of the file containing the camera configuration parameters.")]
        public string ParameterFile { get; set; }

        /// <summary>
        /// Gets or sets a value specifying the order in which grabbed images are delivered.
        /// </summary>
        [Description("The order in which grabbed images are delivered. Delivering only the latest images reduces latency but can skip frames.")]
        public GrabStrategy GrabStrategy { get; set; }

        static void GetImageDepth(PixelType pixelType, out IplDepth depth, out int channels, out PixelType outputFormat)
        {
            switch (pixelType)
            {
                case PixelType.BGR10V1packed:
                case PixelType.BGR10V2packed:
                case PixelType.BGR10packed:
                case PixelType.BGR12packed:
                case PixelType.BGR8packed:
                case PixelType.BGRA8packed:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.BayerBG10:
                case PixelType.BayerBG10pp:
                case PixelType.BayerBG12:
                case PixelType.BayerBG12Packed:
                case PixelType.BayerBG12p:
                case PixelType.BayerBG16:
                case PixelType.BayerBG8:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.BayerGB10:
                case PixelType.BayerGB10pp:
                case PixelType.BayerGB12:
                case PixelType.BayerGB12Packed:
                case PixelType.BayerGB12p:
                case PixelType.BayerGB16:
                case PixelType.BayerGB8:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.BayerGR10:
                case PixelType.BayerGR10pp:
                case PixelType.BayerGR12:
                case PixelType.BayerGR12Packed:
                case PixelType.BayerGR12p:
                case PixelType.BayerGR16:
                case PixelType.BayerGR8:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.BayerRG10:
                case PixelType.BayerRG10pp:
                case PixelType.BayerRG12:
                case PixelType.BayerRG12Packed:
                case PixelType.BayerRG12p:
                case PixelType.BayerRG16:
                case PixelType.BayerRG8:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.Double:
                    outputFormat = PixelType.Double;
                    depth = IplDepth.F64;
                    channels = 1;
                    break;
                case PixelType.Mono10:
                case PixelType.Mono10p:
                case PixelType.Mono10packed:
                case PixelType.Mono12:
                case PixelType.Mono12p:
                case PixelType.Mono12packed:
                case PixelType.Mono16:
                    outputFormat = PixelType.Mono16;
                    depth = IplDepth.U16;
                    channels = 1;
                    break;
                case PixelType.Mono1packed:
                case PixelType.Mono2packed:
                case PixelType.Mono4packed:
                case PixelType.Mono8:
                case PixelType.Mono8signed:
                    outputFormat = PixelType.Mono8;
                    depth = IplDepth.U8;
                    channels = 1;
                    break;
                case PixelType.RGB10packed:
                case PixelType.RGB10planar:
                case PixelType.RGB12V1packed:
                case PixelType.RGB12packed:
                case PixelType.RGB12planar:
                case PixelType.RGB16packed:
                case PixelType.RGB16planar:
                case PixelType.RGB8packed:
                case PixelType.RGB8planar:
                case PixelType.RGBA8packed:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.YUV411packed:
                case PixelType.YUV422_YUYV_Packed:
                case PixelType.YUV422packed:
                case PixelType.YUV444packed:
                    outputFormat = PixelType.BGR8packed;
                    depth = IplDepth.U8;
                    channels = 3;
                    break;
                case PixelType.Undefined:
                default: throw new CaptureException("Undefined pixel type.");
            }
        }

        static Basler.Pylon.GrabStrategy GetGrabStrategy(GrabStrategy grabStrategy)
        {
            switch (grabStrategy)
            {
                case GrabStrategy.OneByOne: return Basler.Pylon.GrabStrategy.OneByOne;
                case GrabStrategy.LatestImages: return Basler.Pylon.GrabStrategy.LatestImages;
                default: throw new ArgumentOutOfRangeException(nameof(grabStrategy));
            }
        }

        /// <summary>
        /// Configures the selected camera before acquisition starts.
        /// </summary>
        /// <param name="handle">A handle to the camera to configure.</param>
        /// <remarks>
        /// This method is called after the parameter file is loaded. The default implementation
        /// sets the camera to continuous acquisition mode. An override should call the base
        /// implementation to keep this configuration.
        /// </remarks>
        protected virtual void Configure(PylonCameraHandle handle)
        {
            var camera = handle.GetCamera();
            camera.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.Continuous);
        }

        /// <summary>
        /// Generates an observable sequence of images acquired from the specified Basler camera.
        /// </summary>
        /// <returns>
        /// A sequence of <see cref="PylonDataFrame"/> objects representing each image acquired from
        /// the camera and the chunk data containing additional information about the image.
        /// </returns>
        public override IObservable<PylonDataFrame> Generate()
        {
            return Observable.Create<PylonDataFrame>((observer, cancellationToken) =>
            {
                return Task.Factory.StartNew(() =>
                {
                    lock (captureLock)
                    {
                        var configFile = ParameterFile;
                        using (var camera = new Camera(SerialNumber))
                        using (var converter = new PixelDataConverter())
                        {
                            camera.Open();
                            if (!string.IsNullOrEmpty(configFile))
                            {
                                camera.Parameters.Load(configFile, ParameterPath.CameraDevice);
                            }

                            try
                            {
                                camera.StreamGrabber.ImageGrabbed += (sender, e) =>
                                {
                                    var result = e.GrabResult;
                                    if (result.GrabSucceeded && result.IsValid)
                                    {
                                        int channels;
                                        IplDepth depth;
                                        PixelType outputFormat;
                                        var size = new Size(result.Width, result.Height);
                                        GetImageDepth(result.PixelTypeValue, out depth, out channels, out outputFormat);
                                        converter.OutputPixelFormat = outputFormat;
                                        var output = new IplImage(size, depth, channels);
                                        converter.Convert(output.ImageData, output.WidthStep * output.Height, result);
                                        using var chunkData = new PylonChunkData(result);
                                        observer.OnNext(new PylonDataFrame(output, chunkData));
                                    }
                                };

                                camera.StreamGrabber.GrabStopped += (sender, e) =>
                                {
                                    if (e.Reason != GrabStopReason.UserRequest)
                                    {
                                        observer.OnError(new CaptureException(e.ErrorMessage));
                                    }
                                };

                                Configure(new PylonCameraHandle(camera));
                                camera.StreamGrabber.Start(GetGrabStrategy(GrabStrategy), GrabLoop.ProvidedByStreamGrabber);
                                cancellationToken.WaitHandle.WaitOne();
                            }
                            finally
                            {
                                camera.StreamGrabber.Stop();
                                camera.Close();
                            }
                        }
                    }
                },
                cancellationToken,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
            });
        }

        class SerialNumberConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
            {
                return true;
            }

            public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {
                var cameras = from camera in CameraFinder.Enumerate()
                              where camera.ContainsKey(CameraInfoKey.SerialNumber)
                              select camera[CameraInfoKey.SerialNumber];
                return new StandardValuesCollection(cameras.ToArray());
            }
        }
    }
}
