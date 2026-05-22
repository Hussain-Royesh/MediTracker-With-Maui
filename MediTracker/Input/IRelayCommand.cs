using System.Windows.Input;

namespace MediTracker.Input
{
    internal interface IRelayCommand : ICommand
    {
        void NotifyCanExecuteChanged();
    }
}
