using Clinic.DAL;
using Clinic.DAL.Models;
using Clinic.Interfaces;
using Clinic.Interfaces.Repository;

namespace Clinic.Interfaces.Repository
{
    public class DbReposSQL : IDbRepos
    {
        private readonly HospitalContext _db;
        public DbReposSQL(HospitalContext db) { _db = db; }

        private IPatientRepository? _patients;
        public IPatientRepository Patients => _patients ??= new PatientRepository(_db);

        public int Save() => _db.SaveChanges();
    }
}