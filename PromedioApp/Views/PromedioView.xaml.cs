using PromedioApp.ViewModels;

namespace PromedioApp.Views;

public partial class PromedioView : ContentPage
{
	public PromedioView()
	{
		InitializeComponent();
        BindingContext = new PromedioViewModel();
    }
}