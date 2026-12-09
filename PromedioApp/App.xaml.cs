using Microsoft.Extensions.DependencyInjection;

namespace PromedioApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.PromedioView());
        }
    }
}