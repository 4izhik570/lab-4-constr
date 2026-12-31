using Clinic.BLL;
using Clinic.Interfaces.Services;
using Ninject.Modules;

public class NinjectRegistrations : NinjectModule // модуль уровня бизнес-логики
{
    public override void Load()
    {
        Bind<IPatientService>().To<PatientService>();
    }
}