using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MediTracker.Models;
using MediTracker.Services;

namespace MediTracker.ViewModels;

public sealed class DoctorListViewModel : INotifyPropertyChanged
{
    private string? statusMessage;
    private bool isBusy;

    public DoctorListViewModel()
    {
        Doctors = new ObservableCollection<Doctor>();
    }

    public ObservableCollection<Doctor> Doctors { get; }

    public bool IsBusy
    {
        get => isBusy;
        private set
        {
            if (isBusy == value)
            {
                return;
            }

            isBusy = value;
            OnPropertyChanged();
        }
    }

    public string? StatusMessage
    {
        get => statusMessage;
        private set
        {
            if (statusMessage == value)
            {
                return;
            }

            statusMessage = value;
            OnPropertyChanged();
        }
    }

    public bool HasDoctors => Doctors.Count > 0;

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        StatusMessage = "Loading doctors...";

        try
        {
            var service = AppServices.GetRequiredService<DoctorService>();
            var doctors = await service.GetAllAsync();

            Doctors.Clear();
            foreach (var doctor in doctors)
            {
                Doctors.Add(doctor);
            }

            StatusMessage = Doctors.Count == 0 ? "No doctors are available right now." : string.Empty;
            OnPropertyChanged(nameof(HasDoctors));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("401") || ex.Message.Contains("Unauthorized"))
        {
            StatusMessage = "Your session expired. Please sign in again.";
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
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
