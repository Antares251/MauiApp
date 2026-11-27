using MauiApp.ViewModels;
using System.Globalization;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	private void OnCelsiusChanged(object? sender, TextChangedEventArgs e)
	{
		if (BindingContext is MainViewModel viewModel &&
			TryParseDouble(e.NewTextValue, out var value))
		{
			viewModel.Celsius = value;
		}
	}

	private void OnFahrenheitChanged(object? sender, TextChangedEventArgs e)
	{
		if (BindingContext is MainViewModel viewModel &&
			TryParseDouble(e.NewTextValue, out var value))
		{
			viewModel.Fahrenheit = value;
		}
	}

	private static bool TryParseDouble(string? text, out double value)
	{
		return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
			|| double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
	}
}
