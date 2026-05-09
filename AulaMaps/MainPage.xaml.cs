
using Microsoft.Maui.Maps;
namespace AulaMaps
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            var location = new Location(-23.51958065985578, -46.59663386643719);
            var mapspan = new MapSpan(location, 0.01, 0.01);
            MeuMapa.MoveToRegion(mapspan);


        }


        
   
    }
}
