using Clinic.Interfaces.DTO;

namespace Clinic.Interfaces.Services;

public interface IPatientService
{
    List<PatientDto> GetAllPatients();
    List<StreetDto> GetAllStreets();
    void AddPatient(PatientDto dto);
    void UpdatePatient(PatientDto dto);
    void DeletePatient(string snils);
}