

using System.Threading.Tasks;

namespace MediTracker;

public partial class AboutUs : ContentPage
{
	public AboutUs()
	{
		InitializeComponent();
	}

	private async void Button_Clicked(object sender, EventArgs e)
	{
        await Shell.Current.GoToAsync("//DashboardPage");
    }

}