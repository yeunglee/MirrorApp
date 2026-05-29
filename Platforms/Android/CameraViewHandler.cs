using Android.Views;
using AndroidX.Camera.Core;
using AndroidX.Camera.Lifecycle;
using AndroidX.Camera.View;
using AndroidX.Lifecycle;
using Microsoft.Maui.Handlers;

namespace MirrorApp;

public partial class CameraViewHandler : ViewHandler<CameraView, PreviewView>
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

    private ProcessCameraProvider? _cameraProvider;
    private Preview? _preview;

    protected override PreviewView CreatePlatformView()
    {
        var ctx = Context ?? global::Android.App.Application.Context;
        var previewView = new PreviewView(ctx)
        {
            LayoutParameters = new ViewGroup.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.MatchParent)
        };
        previewView.SetScaleType(PreviewView.ScaleType.FillCenter!);
        previewView.SetBackgroundColor(Android.Graphics.Color.Black);
        return previewView;
    }

    protected override void ConnectHandler(PreviewView platformView)
    {
        base.ConnectHandler(platformView);
        StartCamera();
    }

    private void StartCamera()
    {
        var activity = Platform.CurrentActivity;
        if (activity is not ILifecycleOwner lifecycleOwner)
            return;

        var cameraProviderFuture = ProcessCameraProvider.GetInstance(activity);
        cameraProviderFuture.AddListener(new Java.Lang.Runnable(() =>
        {
            _cameraProvider = (ProcessCameraProvider)cameraProviderFuture.Get();

            var cameraSelector = VirtualView.CameraLocation == CameraLocation.Front
                ? CameraSelector.DefaultFrontCamera
                : CameraSelector.DefaultBackCamera;

            _preview = new Preview.Builder().Build();
            _preview.SetSurfaceProvider(
                AndroidX.Core.Content.ContextCompat.GetMainExecutor(activity),
                PlatformView.SurfaceProvider!);

            _cameraProvider.UnbindAll();
            _cameraProvider.BindToLifecycle(lifecycleOwner, cameraSelector, _preview);
        }), AndroidX.Core.Content.ContextCompat.GetMainExecutor(activity));
    }

    protected override void DisconnectHandler(PreviewView platformView)
    {
        _cameraProvider?.UnbindAll();
        base.DisconnectHandler(platformView);
    }
}
