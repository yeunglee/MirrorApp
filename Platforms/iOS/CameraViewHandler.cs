using AVFoundation;
using CoreGraphics;
using Microsoft.Maui.Handlers;
using UIKit;

namespace MirrorApp;

public partial class CameraViewHandler : ViewHandler<CameraView, UIView>
{
    public static IPropertyMapper<CameraView, CameraViewHandler> PropertyMapper =
        new PropertyMapper<CameraView, CameraViewHandler>(ViewHandler.ViewMapper)
        {
        };

    public static CommandMapper<CameraView, CameraViewHandler> CommandMapper =
        new(ViewCommandMapper)
        {
        };

    public CameraViewHandler() : base(PropertyMapper, CommandMapper)
    {
    }

    private AVCaptureSession? _captureSession;
    private AVCaptureVideoPreviewLayer? _previewLayer;

    protected override UIView CreatePlatformView()
    {
        var view = new CameraPreviewView
        {
            BackgroundColor = UIColor.Black
        };
        return view;
    }

    protected override void ConnectHandler(UIView platformView)
    {
        base.ConnectHandler(platformView);
        SetupCamera();
    }

    private void SetupCamera()
    {
        _captureSession = new AVCaptureSession();

        var cameraPosition = VirtualView.CameraLocation == CameraLocation.Front
            ? AVCaptureDevicePosition.Front
            : AVCaptureDevicePosition.Back;

        var captureDevice = AVCaptureDevice.GetDefaultDevice(
            AVCaptureDeviceType.BuiltInWideAngleCamera,
            AVMediaTypes.Video,
            cameraPosition);

        if (captureDevice == null) return;

        var input = new AVCaptureDeviceInput(captureDevice, out var error);
        if (error != null) return;

        _captureSession.AddInput(input);

        _previewLayer = new AVCaptureVideoPreviewLayer(_captureSession)
        {
            VideoGravity = AVLayerVideoGravity.ResizeAspectFill
        };

        PlatformView.Layer.AddSublayer(_previewLayer);

        _captureSession.StartRunning();
    }

    public override void PlatformArrange(Microsoft.Maui.Graphics.Rect frame)
    {
        base.PlatformArrange(frame);
        if (_previewLayer != null)
        {
            _previewLayer.Frame = new CGRect(0, 0, frame.Width, frame.Height);
        }
    }

    protected override void DisconnectHandler(UIView platformView)
    {
        _captureSession?.StopRunning();
        _captureSession?.Dispose();
        _captureSession = null;
        base.DisconnectHandler(platformView);
    }

    private class CameraPreviewView : UIView
    {
        public override void LayoutSubviews()
        {
            base.LayoutSubviews();
            if (Layer.Sublayers is { } sublayers)
            {
                foreach (var sublayer in sublayers)
                {
                    sublayer.Frame = Bounds;
                }
            }
        }
    }
}
