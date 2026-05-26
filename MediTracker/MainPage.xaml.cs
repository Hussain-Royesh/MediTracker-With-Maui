using MediTracker.Services;
using MediTracker.ViewModels;

namespace MediTracker
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
            BindingContext = ViewModels.MedicineViewModel.Instance;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ViewModels.MedicineViewModel.Instance.LoadMedicinesAsync();
        }

        private void OnLogoutClicked(object sender, EventArgs e)
        {
            ApiSession.Clear();

            try
            {
                SecureStorage.Remove(nameof(ApiSession.Token));
                SecureStorage.Remove(nameof(ApiSession.UserId));
                SecureStorage.Remove(nameof(ApiSession.FullName));
                SecureStorage.Remove(nameof(ApiSession.Email));
            }
            catch
            {
            }

            if (Application.Current?.Windows.FirstOrDefault() is Window window)
            {
                window.Page = new NavigationPage(new LoginPage());
            }
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ListDoctor));
        }
    }
}
