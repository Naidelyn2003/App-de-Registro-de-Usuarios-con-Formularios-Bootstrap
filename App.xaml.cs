namespace App_de_Registro_de_Usuarios
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "App de Registro de Usuarios" };
        }
    }
}
