using Clinic.Interfaces.Services;
using Clinic.PL.Util;
using Ninject;
using System.Configuration;

namespace Clinic.PL
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            string _conn = System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
            var kernel = new StandardKernel(
                new NinjectRegistrations(),
                new ReposModule(_conn)
            );

            IPatientService patientService = kernel.Get<IPatientService>();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(patientService));
        }
    }
}