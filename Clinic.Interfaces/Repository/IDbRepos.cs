using Clinic.DomainModel.EDM;
using Clinic.Interfaces;
namespace Clinic.Interfaces.Repository
{
    public interface IDbRepos
    {
        IPatientRepository Patients { get; }
        int Save();
    }
}
