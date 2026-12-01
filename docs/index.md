---
title: Getting started
---

# Getting started

`Bonsai.Pylon` acquires images from Basler cameras through the pylon software installed on the machine. Versions from pylon 7.1 to pylon 26.11 are supported.

## Installing the pylon software

Download the [pylon Software Suite] from Basler. The online installer is the smallest download. During installation, select the .NET Framework assemblies, which the installer does not select by default. The separate pylon Runtime package does not include these assemblies, so it cannot be used on its own. The package locates the pylon software through the installation folder recorded by its installer.

If the pylon software or its .NET Framework assemblies are missing, starting a workflow that acquires images fails with an error stating that the `Basler.Pylon` assembly could not be loaded. The same error appears when the installed pylon version is not supported.

## Installing the package

Install `Bonsai.Pylon` using the [Bonsai package manager](https://bonsai-rx.org/docs/articles/packages.html). The package does not include any pylon software, and uses the pylon installation on the machine when the workflow runs.

## Acquiring images

The [`PylonCapture`] operator acquires images from a single camera and emits each image together with its chunk data. Its properties select the camera and configure the acquisition:

- `SerialNumber` selects the camera. The property lists the serial numbers of the cameras connected to the machine.
- `ParameterFile` names a pylon feature stream file, with the `.pfs` extension, containing the camera configuration. The pylon Viewer application can save the current configuration of a camera to this file.
- `GrabStrategy` specifies the order in which grabbed images are delivered. `OneByOne` delivers every image in order of arrival. `LatestImages` delivers only the latest images, which reduces latency but can skip frames.

Acquisition starts when the workflow starts. The parameter file is loaded each time acquisition starts, after which the operator sets the camera to continuous acquisition mode and leaves every other camera setting unchanged. Settings such as exposure time and gain are those stored in the parameter file or already configured on the camera, for example in the pylon Viewer.

Images in monochrome pixel formats are emitted as single-channel images, with 8 or 16 bits per pixel depending on the bit depth of the format. Color pixel formats are converted to color images with 8 bits per channel. A pixel format that cannot be converted raises an error when the first image arrives.

## Reading chunk data

Each frame carries chunk data with additional information about the image, such as the frame counter, the timestamp, the exposure time and the status of the input and output lines. Chunk data must be enabled on the camera, and each chunk selected, for example in the pylon Viewer, before saving the configuration to the parameter file.

The [`ChunkData`] property of each frame exposes the chunk fields as properties, which can be selected directly in the workflow. Which fields are available depends on the camera model and on the chunks enabled in the camera configuration. Reading a field the camera does not provide raises an error.

Chunk fields can only be read during the notification that emits the image, so they must be selected before any operator that buffers or delays images, such as `Zip`, `Buffer` or `Delay`. Reading a chunk field after the notification raises an error.

## Configuring the camera in code

Packages that extend `PylonCapture` can configure the camera before acquisition starts by overriding [`Configure`]. The camera is obtained from the handle with `GetCamera`, and is only valid during the call. The default implementation sets the camera to continuous acquisition mode, so an override calls the base method to keep it.

Properties of a derived operator should not use types from the pylon software, which prevent the operator from loading before the pylon software is located.

<!-- Reference Style Links -->
[pylon Software Suite]: https://www.baslerweb.com/en/software/pylon/
[`PylonCapture`]: xref:Bonsai.Pylon.PylonCapture
[`ChunkData`]: xref:Bonsai.Pylon.PylonDataFrame.ChunkData
[`Configure`]: xref:Bonsai.Pylon.PylonCapture.Configure(Bonsai.Pylon.PylonCameraHandle)
