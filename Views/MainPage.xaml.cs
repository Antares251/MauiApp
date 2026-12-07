using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel) => InitializeComponent();
	void saludar(object sender, EventArgs e)
	{
		
			if (string.IsNullOrEmpty(txtNombre.Text))
			{
				DisplayAlert("Error", "Escriba su nombre, de eso trata la aplicacion", "OK");
				lblSaludo.Text = " ";
				return;
			}
			lblSaludo.Text = $"Hola {txtNombre.Text}";
}
}
