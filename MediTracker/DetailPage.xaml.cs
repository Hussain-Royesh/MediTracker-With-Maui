namespace MediTracker;

public partial class MedicineDetailPage : ContentPage
{
	public MedicineDetailPage()
	{
		InitializeComponent();
        BindingContext = ViewModels.MedicineViewModel.Instance;
	}
}
