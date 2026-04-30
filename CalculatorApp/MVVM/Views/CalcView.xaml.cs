using CalculatorApp.MVVM.ViewModels;

namespace CalculatorApp.MVVM.Views;

public partial class CalcView : ContentPage
{
	public CalcView()
	{
		InitializeComponent();
		BindingContext = new CalcViewModel();

	}
}