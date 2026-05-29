namespace MirrorApp;

public class CameraView : View
{
    public static readonly BindableProperty CameraLocationProperty =
        BindableProperty.Create(nameof(CameraLocation), typeof(CameraLocation), typeof(CameraView), CameraLocation.Front);

    public CameraLocation CameraLocation
    {
        get => (CameraLocation)GetValue(CameraLocationProperty);
        set => SetValue(CameraLocationProperty, value);
    }
}

public enum CameraLocation
{
    Front,
    Rear
}
