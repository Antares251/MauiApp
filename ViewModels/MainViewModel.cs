using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
	private double _celsius;
	private double _fahrenheit;
	private bool _actualzado;

	public MainViewModel()
	{
		modificarCelsius = new Command(() => convertCelsiusToFahrenheit(Celsius));
		modificarFahrenheit = new Command(() => convertFahrenheitToCelsius(Fahrenheit));
	}

	public double Celsius
	{
		get => _celsius;
		set
		{
			if (_celsius == value)
				return;

			_celsius = value;
			OnPropertyChanged();

			if (!_actualzado)
			{
				_actualzado = true;
				Fahrenheit = _celsius * 9 / 5 + 32;
				_actualzado = false;
			}
		}
	}

	public double Fahrenheit
	{
		get => _fahrenheit;
		set
		{
			if (_fahrenheit == value)
				return;

			_fahrenheit = value;
			OnPropertyChanged();

			if (!_actualzado)
			{
				_actualzado = true;
				Celsius = (_fahrenheit - 32) * 5 / 9;
				_actualzado = false;
			}
		}
	}

	public ICommand modificarCelsius { get; }
	public ICommand modificarFahrenheit { get; }


	public double convertCelsiusToFahrenheit(double value)
	{
		Celsius = value;
		Fahrenheit = Celsius * 9 / 5 + 32;
		return Fahrenheit;
	}

	public double convertFahrenheitToCelsius(double value)
	{
		Fahrenheit = value;
		Celsius = (Fahrenheit - 32) * 5 / 9;
		return Celsius;
	}
		

	public event PropertyChangedEventHandler? PropertyChanged;
	private void OnPropertyChanged([CallerMemberName] string? name = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
