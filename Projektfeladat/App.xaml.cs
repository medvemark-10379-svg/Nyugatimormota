using Projektfeladat.interfaces;
using Projektfeladat.mvvm.model;
using Projektfeladat.mvvm.view;
using Projektfeladat.repository;

namespace Projektfeladat
{
    public partial class App : Application
    {
        public static menhelyrepository<Menhely> Menhelyrepo { get; private set; }
        public App(menhelyrepository<Menhely> repo)
        {
            InitializeComponent();
            Menhelyrepo = repo;
            MainPage = new NavigationPage(new MenhelyView());
        }
    }
}
