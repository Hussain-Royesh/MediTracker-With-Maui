using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MediTracker.Input;
using MediTracker.Models;
using MediTracker.Services;

namespace MediTracker.ViewModels
{
    internal sealed class MedicineViewModel : INotifyPropertyChanged
    {
        private static readonly MedicineViewModel instance = new();

        private string newMedicineName = string.Empty;
        private string? newMedicineDosage;
        private string? newMedicineNotes;
        private TimeSpan? newMedicineReminderTime = TimeSpan.FromHours(8);
        private bool newMedicineIsTaken;
        private Medicine? selectedMedicine;

        private MedicineViewModel()
        {
            Medicines = new ObservableCollection<Medicine>();
            AddCommand = new RelayCommand(AddMedicine);
            DeleteCommand = new RelayCommand(DeleteMedicine);
            MarkAsTakenCommand = new RelayCommand(MarkAsTaken);
            SaveCommand = new RelayCommand(SaveMedicine);
            OpenAddPageCommand = new RelayCommand(async () => await Shell.Current.GoToAsync("AddMedicinePage"));
            OpenDetailPageCommand = new RelayCommand(OpenDetailPage);
            BackCommand = new RelayCommand(async () => await Shell.Current.GoToAsync(".."));
        }

        public static MedicineViewModel Instance => instance;

        public ObservableCollection<Medicine> Medicines { get; }

        public Medicine? SelectedMedicine
        {
            get => selectedMedicine;
            set
            {
                if (selectedMedicine == value)
                {
                    return;
                }

                selectedMedicine = value;
                OnPropertyChanged();
            }
        }

        public string NewMedicineName
        {
            get => newMedicineName;
            set
            {
                if (newMedicineName == value)
                {
                    return;
                }

                newMedicineName = value;
                OnPropertyChanged();
            }
        }

        public string? NewMedicineDosage
        {
            get => newMedicineDosage;
            set
            {
                if (newMedicineDosage == value)
                {
                    return;
                }

                newMedicineDosage = value;
                OnPropertyChanged();
            }
        }

        public string? NewMedicineNotes
        {
            get => newMedicineNotes;
            set
            {
                if (newMedicineNotes == value)
                {
                    return;
                }

                newMedicineNotes = value;
                OnPropertyChanged();
            }
        }

        public TimeSpan? NewMedicineReminderTime
        {
            get => newMedicineReminderTime;
            set
            {
                if (newMedicineReminderTime == value)
                {
                    return;
                }

                newMedicineReminderTime = value;
                OnPropertyChanged();
            }
        }

        public bool NewMedicineIsTaken
        {
            get => newMedicineIsTaken;
            set
            {
                if (newMedicineIsTaken == value)
                {
                    return;
                }

                newMedicineIsTaken = value;
                OnPropertyChanged();
            }
        }

        public IRelayCommand AddCommand { get; }
        public IRelayCommand DeleteCommand { get; }
        public IRelayCommand MarkAsTakenCommand { get; }
        public IRelayCommand SaveCommand { get; }
        public IRelayCommand OpenAddPageCommand { get; }
        public IRelayCommand OpenDetailPageCommand { get; }
        public IRelayCommand BackCommand { get; }

        public async Task LoadMedicinesAsync()
        {
            try
            {
                var service = AppServices.GetRequiredService<MedicineService>();
                var medicines = await service.GetAllAsync();

                Medicines.Clear();
                foreach (var medicine in medicines)
                {
                    Medicines.Add(medicine);
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("401") || ex.Message.Contains("Unauthorized"))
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
        }

        private async void AddMedicine()
        {
            if (string.IsNullOrWhiteSpace(NewMedicineName))
            {
                return;
            }

            var service = AppServices.GetRequiredService<MedicineService>();
            var created = await service.CreateAsync(
                NewMedicineName.Trim(),
                NewMedicineDosage?.Trim(),
                NewMedicineNotes?.Trim(),
                NewMedicineReminderTime,
                NewMedicineIsTaken);
            Medicines.Insert(0, created);

            NewMedicineName = string.Empty;
            NewMedicineDosage = string.Empty;
            NewMedicineNotes = string.Empty;
            NewMedicineReminderTime = TimeSpan.FromHours(8);
            NewMedicineIsTaken = false;
            await Shell.Current.GoToAsync("..");
        }

        private async void DeleteMedicine(object? parameter)
        {
            if (parameter is not Medicine medicine)
            {
                return;
            }

            var service = AppServices.GetRequiredService<MedicineService>();
            await service.DeleteAsync(medicine);
            Medicines.Remove(medicine);

            if (ReferenceEquals(SelectedMedicine, medicine))
            {
                SelectedMedicine = null;
            }
        }

        private async void MarkAsTaken(object? parameter)
        {
            if (parameter is not Medicine medicine)
            {
                return;
            }

            medicine.IsTaken = true;
            var service = AppServices.GetRequiredService<MedicineService>();
            await service.UpdateAsync(medicine);
        }

        private async void SaveMedicine(object? parameter)
        {
            if (parameter is not Medicine medicine)
            {
                return;
            }

            var service = AppServices.GetRequiredService<MedicineService>();
            await service.UpdateAsync(medicine);
            await Shell.Current.GoToAsync("..");
        }

        private async void OpenDetailPage(object? parameter)
        {
            if (parameter is not Medicine medicine)
            {
                return;
            }

            SelectedMedicine = medicine;
            await Shell.Current.GoToAsync("MedicineDetailPage");
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
