using MediTracker.Services;

namespace MediTracker;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(FullNameEntry.Text)
            || string.IsNullOrWhiteSpace(EmailEntry.Text)
            || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            StatusLabel.Text = "Full name, email, and password are required.";
            return;
        }

        try
        {
            var authService = AppServices.GetRequiredService<AuthService>();
            var result = await authService.RegisterAsync(FullNameEntry.Text, EmailEntry.Text, PasswordEntry.Text);
            await authService.SaveSessionAsync(result);

            if (Application.Current?.Windows.FirstOrDefault() is Window window)
            {
                window.Page = new AppShell();
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = ex.Message;
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
