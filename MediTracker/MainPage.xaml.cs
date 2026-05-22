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

        private void Button_Clicked(object sender, EventArgs e)
        {
            DisplayAlert("Available Doctor", "1- Dr.Ali Akbar" + " " +
                "       2- Dr.Taher Ali Azizi  " + "3.Dr.Nasima Nikzad" + "   " , "Close");
        }
        
    }
}
