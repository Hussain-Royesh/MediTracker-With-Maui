namespace MediTracker;

public partial class AddMedicinePage : ContentPage
{
	public AddMedicinePage()
	{
		InitializeComponent();
        BindingContext = ViewModels.MedicineViewModel.Instance;
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        if (BindingContext is not ViewModels.MedicineViewModel viewModel)
        {
            return;
        }

        viewModel.NewMedicineName = string.Empty;
        viewModel.NewMedicineDosage = string.Empty;
        viewModel.NewMedicineNotes = string.Empty;
        viewModel.NewMedicineReminderTime = TimeSpan.FromHours(8);
        viewModel.NewMedicineIsTaken = false;
    }
}
