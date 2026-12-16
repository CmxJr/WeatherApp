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

    // Returns the custom profile image path if saved; otherwise falls back to the selected character avatar
    public static string GetProfileImageSource()
    {
        // Read the saved custom image path from local Preferences
        string customPath = Preferences.Get("CustomProfilePath", string.Empty);

        // If a custom photo was picked and still exists on disk, return its file path
        if (!string.IsNullOrEmpty(customPath) && File.Exists(customPath))
        {
            return customPath;
        }

        // Otherwise, read the chosen character ("cat" or "robot") and return its default portrait
        string character = Preferences.Get("SelectedCharacter", "cat");
        return $"{character}_profile.jpeg";
    }


    // Opens the device FilePicker, copies the chosen image to AppDataDirectory, and updates the UI
    private async void BTNUpdatePicture_Clicked(object? sender, EventArgs e)
	{
		try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a profile picture",
                FileTypes = FilePickerFileType.Images
            });

            // Stop if the user cancelled the picker
            if (result == null)
            {
                return;
            }

            // Build a permanent destination path inside the app's local data directory
            string extension = Path.GetExtension(result.FileName);
            string localFilePath = Path.Combine(FileSystem.Current.AppDataDirectory, $"custom_avatar{extension}");

            // Copy the picked image stream into AppDataDirectory so it persists after app restart
            using Stream sourceStream = await result.OpenReadAsync();
            using FileStream localFileStream = File.Create(localFilePath);
            await sourceStream.CopyToAsync(localFileStream);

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