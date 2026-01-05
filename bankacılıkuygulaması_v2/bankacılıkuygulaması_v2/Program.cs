using bankacılıkuygulaması_v2.Forms;

namespace bankacılıkuygulaması_v2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            // Login formunu göster
            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.CurrentUser != null)
            {
                // Giriş başarılı, dashboard'u göster
                var dashboardForm = new DashboardForm(loginForm.CurrentUser);
                Application.Run(dashboardForm);
            }
        }
    }
}
