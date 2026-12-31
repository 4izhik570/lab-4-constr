using Clinic.DomainModel.EDM;
namespace Clinic.Interfaces;

public interface IPatientRepository
{
    List<Patient> GetAll();
    List<Street> GetAllStreets();
    Patient? GetBySnils(string snils);
    void Add(Patient patient);
    void Update(Patient patient);
    void Delete(string snils);
}
