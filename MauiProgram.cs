using Microsoft.Extensions.Logging;
#if MAUI_DEVFLOW
using Microsoft.Maui.DevFlow.Agent;
#endif

namespace MauiApp;

public static class MauiProgram
{
	public static Microsoft.Maui.Hosting.MauiApp CreateMauiApp()
	{
		var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder();
#if MAUI_DEVFLOW
		builder.AddMauiDevFlowAgent();
#endif
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				// fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		// Inyección de dependencias
		builder.Services.AddSingleton<ViewModels.MainViewModel>();
		builder.Services.AddSingleton<Views.MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
