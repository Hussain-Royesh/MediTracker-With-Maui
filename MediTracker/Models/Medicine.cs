using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MediTracker.Models
{
    public class Medicine : INotifyPropertyChanged
    {
        private int id;
        private string name = string.Empty;
        private string? dosage;
        private string? notes;
        private TimeSpan? reminderTime;
        private bool isTaken;

        public int Id
        {
            get => id;
            set
            {
                if (id == value)
                {
                    return;
                }

                id = value;
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (name == value)
                {
                    return;
                }

                name = value;
                OnPropertyChanged();
            }
        }

        public string? Dosage
        {
            get => dosage;
            set
            {
                if (dosage == value)
                {
                    return;
                }

                dosage = value;
                OnPropertyChanged();
            }
        }

        public string? Notes
        {
            get => notes;
            set
            {
                if (notes == value)
                {
                    return;
                }

                notes = value;
                OnPropertyChanged();
            }
        }

        public TimeSpan? ReminderTime
        {
            get => reminderTime;
            set
            {
                if (reminderTime == value)
                {
                    return;
                }

                reminderTime = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ReminderText));
            }
        }

        public bool IsTaken
        {
            get => isTaken;
            set
            {
                if (isTaken == value)
                {
                    return;
                }

                isTaken = value;
                OnPropertyChanged();
            }
        }

        public string StatusText => IsTaken ? "Taken" : "Not taken";
        public string ReminderText => ReminderTime.HasValue
            ? DateTime.Today.Add(ReminderTime.Value).ToString("hh:mm tt")
            : "No reminder set";

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(IsTaken))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusText)));
            }
        }
    }
}
