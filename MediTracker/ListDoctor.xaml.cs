using MediTracker.Models;
using MediTracker.ViewModels;

namespace MediTracker;

public partial class ListDoctor : ContentPage
{
    private readonly DoctorListViewModel viewModel = new();

    public ListDoctor()
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();
    }

    private async void OnCallClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Doctor doctor)
        {
            try
            {
                PhoneDialer.Default.Open(doctor.PhoneNumber);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Call not available", ex.Message, "Close");
            }
        }
    }

    private async void OnWhatsAppClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Doctor doctor)
        {
            var number = doctor.WhatsAppNumber.Replace("+", string.Empty).Replace(" ", string.Empty);
            var url = $"https://wa.me/{number}";

            try
            {
                await Launcher.Default.OpenAsync(new Uri(url));
            }
            catch (Exception ex)
            {
                await DisplayAlert("WhatsApp not available", ex.Message, "Close");
            }
        }
    }
    private void OnTerminClicked(object sender, EventArgs e)
    {
        DisplayAlert("Available Appointment", "Kinldy Leave A message to Book A new Appointment", "Book an Appointment");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//DashboardPage");
    }
}
