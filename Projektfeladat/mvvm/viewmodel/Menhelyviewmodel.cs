using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Projektfeladat.mvvm.model;
using PropertyChanged;

namespace Projektfeladat.mvvm.viewmodel
{
    [AddINotifyPropertyChangedInterface]
    public class Menhelyviewmodel
    {
        public List<Menhely> Jegyzetek { get; set; } = new List<Menhely>();
        public Menhely AktualisJegyzet { get; set; }

        public ICommand DeleteCommand { get; set; }

        public Menhelyviewmodel()
        {
            GetJegyzetek();
            DeleteCommand = new Command(async () =>
            {
                var result = await Application.Current.MainPage.DisplayAlert("Törlés", "Biztosan törli?", "Igen", "Nem");
                if (result)
                {
                    App.Menhelyrepo.DeleteItem(AktualisJegyzet);
                    await Application.Current.MainPage.DisplayAlert("Törlés", App.Menhelyrepo.StatusMsg, "Ok");
                    GetJegyzetek();
                }
            });
        }

        public void GetJegyzetek()
        {
            Jegyzetek = App.Menhelyrepo.GetItems();
        }

    }
}