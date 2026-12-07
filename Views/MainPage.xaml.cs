using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage() => InitializeComponent();

	void OnOrdenar(Object sender, EventArgs e)
	{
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

		lblResumen.Text=$"Orden: {tamano} con {string.Join(", ",extras)}. Total: ${total}";

	}
}
