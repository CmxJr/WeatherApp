namespace WeatherAppTutorial;
public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    // Runs every time ProfilePage is displayed to sync the image with current Preferences/files
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ProfileImage.Source = App.GetProfileImageSource();
    }


    // Opens the device FilePicker, copies the chosen image to AppDataDirectory, and updates the UI
    private async void BTNUpdatePicture_Clicked(object? sender, EventArgs e)
	{
		try
        {
            // Workaround: FilePicker.Default.PickAsync returns null on MacCatalyst, so MediaPicker.PickPhotosAsync
            // is used only on macOS (non-obsolete API) while Android and Windows use FilePicker as required.
            FileResult? result;

            #if MACCATALYST
                var photos = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions
                {
                    Title = "Select a profile picture",
                    SelectionLimit = 1
                });
                result = photos?.FirstOrDefault();
            #else
                result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select a profile picture",
                    FileTypes = FilePickerFileType.Images
                });
            #endif

                if (result == null)
                    return;

            // Build a permanent destination path inside the app's local data directory
            string extension = Path.GetExtension(result.FileName);
            string localFilePath = Path.Combine(FileSystem.Current.AppDataDirectory, $"custom_avatar{extension}");

            // Copy the picked image stream into AppDataDirectory so it persists after app restart
            // Read picked file as bytes and write cleanly with File.WriteAllBytesAsync
            using (Stream sourceStream = await result.OpenReadAsync())
            using (MemoryStream ms = new MemoryStream())
            {
                await sourceStream.CopyToAsync(ms);
                await File.WriteAllBytesAsync(localFilePath, ms.ToArray());
            }

            // Save the permanent file path in Preferences and refresh the Image control
            Preferences.Set("CustomProfilePath", localFilePath);
            
            ProfileImage.Source = App.GetProfileImageSource();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not load image: {ex.Message}", "OK");
        }
	}

    // Deletes the custom photo from disk, clears Preferences, and reverts to the selected character
    private async void BTNDeletePicture_Clicked(object? sender, EventArgs e)
	{
		try
        {
            string customPath = Preferences.Get("CustomProfilePath", string.Empty);

            if (!string.IsNullOrEmpty(customPath) && File.Exists(customPath))
            {
                File.Delete(customPath);
            }

            Preferences.Remove("CustomProfilePath");

            // Automatically resolves back to cat_profile.jpeg or robot_profile.jpeg
            ProfileImage.Source = App.GetProfileImageSource();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not delete image: {ex.Message}", "OK");
        }
	}

   
}