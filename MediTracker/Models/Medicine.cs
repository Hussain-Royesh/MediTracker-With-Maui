using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MediTracker.Models
{
    internal class Medicine : INotifyPropertyChanged
    {
        private string name = string.Empty;
        private bool isTaken;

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
