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
    }
}
