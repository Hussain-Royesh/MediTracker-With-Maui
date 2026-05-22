using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MediTracker.Input;
using MediTracker.Models;

namespace MediTracker.ViewModels
{
    internal sealed class MedicineViewModel : INotifyPropertyChanged
    {
        private static readonly MedicineViewModel instance = new();

        private string newMedicineName = string.Empty;
        private Medicine? selectedMedicine;

        private MedicineViewModel()
        {
            Medicines = new ObservableCollection<Medicine>();
            AddCommand = new RelayCommand(AddMedicine);
            DeleteCommand = new RelayCommand(DeleteMedicine);
            MarkAsTakenCommand = new RelayCommand(MarkAsTaken);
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

        public IRelayCommand AddCommand { get; }
        public IRelayCommand DeleteCommand { get; }
        public IRelayCommand MarkAsTakenCommand { get; }
        public IRelayCommand OpenAddPageCommand { get; }
        public IRelayCommand OpenDetailPageCommand { get; }
        public IRelayCommand BackCommand { get; }

        private async void AddMedicine()
        {
            if (string.IsNullOrWhiteSpace(NewMedicineName))
            {
                return;
            }

            Medicines.Add(new Medicine
            {
                Name = NewMedicineName.Trim(),
                IsTaken = false
            });

            NewMedicineName = string.Empty;
            await Shell.Current.GoToAsync("..");
        }

        private void DeleteMedicine(object? parameter)
        {
            if (parameter is not Medicine medicine)
            {
                return;
            }

            Medicines.Remove(medicine);

            if (ReferenceEquals(SelectedMedicine, medicine))
            {
                SelectedMedicine = null;
            }
        }

        private void MarkAsTaken(object? parameter)
        {
            if (parameter is not Medicine medicine)
            {
                return;
            }

            medicine.IsTaken = true;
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
