using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Xml;
using Bonsai.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Pylon.Tests
{
    [TestClass]
    public class PylonCaptureTests
    {
        const string PylonAssemblyName = "Basler.Pylon";

        static object LoadWorkflowElement(string resourceName)
        {
            var assembly = typeof(PylonCaptureTests).Assembly;
            using var stream = assembly.GetManifestResourceStream(typeof(PylonCaptureTests).Namespace + "." + resourceName);
            using var reader = XmlReader.Create(stream);
            reader.MoveToContent();
            var builder = (WorkflowBuilder)WorkflowBuilder.Serializer.Deserialize(reader);
            return ExpressionBuilder.GetWorkflowElement(builder.Workflow.Single().Value);
        }

        static void AssertPylonNotLoaded()
        {
            var loaded = AppDomain.CurrentDomain.GetAssemblies().Any(
                assembly => assembly.GetName().Name == PylonAssemblyName);
            Assert.IsFalse(loaded, "The pylon assembly was loaded.");
        }

        [TestMethod]
        public void Deserialize_SavedWorkflow_RestoresCapture()
        {
            // A saved capture operator loads without the pylon software and restores every property.
            var element = LoadWorkflowElement("PylonCapture.bonsai");
            Assert.IsInstanceOfType(element, typeof(PylonCapture));
            var capture = (PylonCapture)element;
            Assert.AreEqual("12345678", capture.SerialNumber);
            Assert.AreEqual("camera.pfs", capture.ParameterFile);
            Assert.AreEqual(GrabStrategy.LatestImages, capture.GrabStrategy);
            AssertPylonNotLoaded();
        }

        [TestMethod]
        public void Deserialize_ConfigureOverride_RestoresSubclass()
        {
            // A saved subclass overriding the camera configuration loads without the pylon software.
            var element = LoadWorkflowElement("ConfiguredCapture.bonsai");
            Assert.IsInstanceOfType(element, typeof(ConfiguredCapture));
            var capture = (ConfiguredCapture)element;
            Assert.AreEqual("12345678", capture.SerialNumber);
            Assert.AreEqual(2.5, capture.Gain);
            AssertPylonNotLoaded();
        }

        [TestMethod]
        public void GetProperties_ConfigureOverride_ResolvesWithoutPylon()
        {
            // The properties of a subclass are described and read in plain C# without the pylon software.
            var capture = new ConfiguredCapture { GrabStrategy = GrabStrategy.LatestImages, Gain = 2.5 };
            var properties = TypeDescriptor.GetProperties(capture);
            Assert.AreEqual(GrabStrategy.LatestImages, properties[nameof(PylonCapture.GrabStrategy)].GetValue(capture));
            Assert.AreEqual(2.5, properties[nameof(ConfiguredCapture.Gain)].GetValue(capture));
            AssertPylonNotLoaded();
        }
    }
}
