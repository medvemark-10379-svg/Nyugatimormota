using System.Diagnostics;
using Projektfeladat.mvvm.model;
using Projektfeladat.mvvm.viewmodel;

namespace Projektfeladat.mvvm.view;

public partial class MenhelyInput : ContentPage
{

    bool modosit = false;
    string resultopen;
public MenhelyInput()
{
    InitializeComponent();
}

public MenhelyInput(bool modosit, Menhelyviewmodel vm)
{
    InitializeComponent();
    this.modosit = modosit;
    BindingContext = vm;
}

private async void buttonInput_Clicked(object sender, EventArgs e)
{
    var vm = BindingContext as Menhelyviewmodel;

    if (modosit)
    {
        labelCim.Text = "Adatok módosítása";
        var result = await DisplayAlert("Módosítás", "Biztosan módosítja?", "Igen", "Nem");
        if (result)
        {
            App.Menhelyrepo.UpdateItem(vm.AktualisJegyzet);
            await DisplayAlert("Módosítás", App.Menhelyrepo.StatusMsg, "Ok");
            vm.GetJegyzetek();
        }

    }
    else
    {
        var ujJegyzet = new Menhely {hely= (string)LegordoluMenu.SelectedItem  ,Kep = resultopen, Nev = entryCim.Text, Leiras = entrySzoveg.Text };
        App.Menhelyrepo.NewItem(ujJegyzet);
        await DisplayAlert("Állat hozzáadva", App.Menhelyrepo.StatusMsg, "Ok");
        vm.GetJegyzetek();
    }
}

    private async void buttonKep_Clicked(object sender, EventArgs e)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Válassz egy képet",
            FileTypes = FilePickerFileType.Images 
        });

        if (result != null)
        {
            string filePath = result.FullPath;
            resultopen = result.FullPath;
        }
        else
        {
            await DisplayAlert("Hiba", "Nem választott képet", "Ok");
        }

    }
}