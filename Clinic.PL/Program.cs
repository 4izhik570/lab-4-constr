using Clinic.Interfaces.Services;
using Clinic.PL.Util;
using Ninject;

namespace Clinic.PL
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var kernel = new StandardKernel(
                new NinjectRegistrations(),
                new ReposModule("Host=localhost;Port=5432;Database=kozyrevLabs;Username=postgres;Password=admin")
            );

            IPatientService patientService = kernel.Get<IPatientService>();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(patientService));
        }
    }
}