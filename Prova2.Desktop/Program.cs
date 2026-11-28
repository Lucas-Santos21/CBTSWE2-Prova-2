namespace Prova2.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(
                new Forms.UsuariosForm()
            );
        }
    }
}