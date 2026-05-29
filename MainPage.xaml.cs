namespace MirrorApp;

public partial class MainPage : ContentPage
{
    private bool _cameraStarted;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CheckAndStartCameraAsync();
    }

    private async Task CheckAndStartCameraAsync()
    {
        if (_cameraStarted)
            return;

        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();

        if (status != PermissionStatus.Granted)
        {
            while (true)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();

                if (status == PermissionStatus.Granted) break;

                bool continueRequest = await DisplayAlertAsync(
                    AppResources.GetString("CameraPermissionTitle"),
                    AppResources.GetString("CameraPermissionMessage"),
                    AppResources.GetString("ContinueToRequest"),
                    AppResources.GetString("Exit"));

                if (!continueRequest)
                {
                    Application.Current?.Quit();
                    return;
                }

            }
        }

        StartCamera();
    }

    private void StartCamera()
    {
        _cameraStarted = true;
        Content = new CameraView
        {
            CameraLocation = CameraLocation.Front,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
    }
}
