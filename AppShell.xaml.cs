using UNITCONVERTER.ViewModel;
namespace UNITCONVERTER
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("converterpage", typeof(ConverterPageViewModel));
        }
    }
}
