namespace MediTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AddMedicinePage), typeof(AddMedicinePage));
            Routing.RegisterRoute(nameof(MedicineDetailPage), typeof(MedicineDetailPage));
            Routing.RegisterRoute(nameof(AboutUs), typeof(AboutUs));
            Routing.RegisterRoute(nameof(ListDoctor), typeof(ListDoctor));
        }
    }
}
