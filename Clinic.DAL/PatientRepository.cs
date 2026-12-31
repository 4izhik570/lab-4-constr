using Microsoft.EntityFrameworkCore;
using Clinic.DomainModel.EDM;
using Clinic.Interfaces;
using Clinic.DAL.Models;

namespace Clinic.DAL;

public class PatientRepository : IPatientRepository
{
    private HospitalContext _hc;
    public PatientRepository(HospitalContext hospitalContext)
    {
        _hc = hospitalContext;
    }
    public List<Patient> GetAll()
    {
        return _hc.Patients.Include(p => p.Street).ToList();
    }
    public List<Street> GetAllStreets()
    {
        return _hc.Streets.OrderBy(s => s.Name).ToList();
    }
    public Patient? GetBySnils(string snils)
    {
        return _hc.Patients.AsNoTracking().FirstOrDefault(p => p.Snils == snils);
    }

    public void Add(Patient patient)
    {
        _hc.Patients.Add(patient);
        // SaveChanges() не нужен, ведь мы используем Unit of Work
    }

    public void Update(Patient patient) // обновляем конкретного пациента, а не всех
    {
        var existing = _hc.Patients.Find(patient.Snils); // existing - отслеживанемая сущность благодаря присваиванию HospitalContext
        if (existing == null) return;

        existing.Fio = patient.Fio; // EF отслеживает изменения
        existing.Pol = patient.Pol;
        existing.Birthdate = patient.Birthdate;
        existing.Streetid = patient.Streetid;
        existing.Workplace = patient.Workplace;
        existing.Polis = patient.Polis;
        existing.CardNum = patient.CardNum;
        existing.FlatNum = patient.FlatNum;
        existing.HouseNum = patient.HouseNum;
    }

    public void Delete(string snils)
    {
        var entity = _hc.Patients.Find(snils);
        if (entity != null)
        {
            _hc.Patients.Remove(entity);
        }
    }
}
