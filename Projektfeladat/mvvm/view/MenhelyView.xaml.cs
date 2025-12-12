using Projektfeladat.mvvm.viewmodel;

namespace Projektfeladat.mvvm.view;

public partial class MenhelyView : ContentPage
{
	public MenhelyView()
	{
		InitializeComponent();
        BindingContext = new Menhelyviewmodel();
    }
    private void buttonUj_Clicked(object sender, EventArgs e)
    {
        var vm = BindingContext as Menhelyviewmodel;
        Navigation.PushAsync(new MenhelyInput { BindingContext = vm });
    }

    private void buttonModosit_Clicked(object sender, EventArgs e)
    {
        var vm = BindingContext as Menhelyviewmodel;
        Navigation.PushAsync(new MenhelyInput(true, vm));
    }

    private void buttonTorol_Clicked(object sender, EventArgs e)
    {

    }
}