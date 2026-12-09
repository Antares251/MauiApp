using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage() => InitializeComponent();

	void OnOrdenar(Object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtNombre.Text))
		{
			DisplayAlert("Error", "Debe ingresar su nombre", "Aceptar");
			return;
		}
		string tamano = "Mediana";
		int total=120;

		if (rdbChica.IsChecked)
		{
			tamano = "Chica";
			total = 80;
		}
		else if (rdbMediana.IsChecked)
		{
			tamano = "Mediana";
			total =120;
		}
		else if (rdbGrande.IsChecked)
		{
			tamano = "Grande";
			total = 200;
		}

		var extras = new List <string> ();
		if(chkJamon.IsChecked) extras.Add("Jamon");
		if(chkPepperoni.IsChecked) extras.Add("Pepperoni");
		if(chkChamp.IsChecked) extras.Add("Champinones");
		if(chkQueso.IsChecked) extras.Add("Queso");
		if(chkCebolla.IsChecked) extras.Add("Cebolla");
		if(chkPimiento.IsChecked) extras.Add("Pimiento");
		if(chkAceitunas.IsChecked) extras.Add("Aceitunas");
		if(chkTocino.IsChecked) extras.Add("Tocino");

		total += extras.Count *10;

		if (pckEntrega.SelectedIndex == -1)
		{
			DisplayAlert("Error", "Debe seleccionar el tipo de entrega", "Aceptar");
			return;
		}
		else if (pckEntrega.SelectedIndex == 1)
		{
			total += 50;
		}
		lblResumen.Text=$"Cliente: {txtNombre.Text} - Orden: {tamano} con {string.Join(", ",extras)}. Total: ${total}";


	}

	void OnLimpiar(Object sender, EventArgs e)
	{
		txtNombre.Text = string.Empty;
		rdbMediana.IsChecked = true;
		chkJamon.IsChecked = false;
		chkPepperoni.IsChecked = false;
		chkChamp.IsChecked = false;
		chkQueso.IsChecked = false;
		chkCebolla.IsChecked = false;
		chkPimiento.IsChecked = false;
		chkAceitunas.IsChecked = false;
		chkTocino.IsChecked = false;
		pckEntrega.SelectedIndex = -1;
		lblResumen.Text="Aqui se mostrará el resumen de la orden";

	}
}
