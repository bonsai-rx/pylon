using Basler.Pylon;

namespace Bonsai.Pylon.Tests
{
    public class ConfiguredCapture : PylonCapture
    {
        public double Gain { get; set; }

        protected override void Configure(PylonCameraHandle handle)
        {
            base.Configure(handle);
            var camera = handle.GetCamera();
            camera.Parameters[PLCamera.Gain].SetValue(Gain);
        }
    }
}
