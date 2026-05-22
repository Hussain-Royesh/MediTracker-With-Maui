namespace MediTracker;

public partial class AddMedicinePage : ContentPage
{
	public AddMedicinePage()
	{
		InitializeComponent();
        BindingContext = ViewModels.MedicineViewModel.Instance;
    }
}
