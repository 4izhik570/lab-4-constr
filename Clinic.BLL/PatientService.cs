using Clinic.DomainModel.EDM;
using Clinic.Interfaces;
using Clinic.Interfaces.DTO;
using Clinic.Interfaces.Repository;
using Clinic.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.BLL
{
    public class PatientService : IPatientService
    {
        private readonly IDbRepos db;
        public PatientService(IDbRepos repos)
        {
            db = repos;
        }

        public List<PatientDto> GetAllPatients()
        {
            return db.Patients.GetAll().Select(p => new PatientDto
            {
                Snils = p.Snils,
                Fio = p.Fio,
                Pol = p.Pol,
                Birthdate = p.Birthdate,
                StreetId = p.Streetid,
                StreetName = p.Street?.Name,
                Workplace = p.Workplace,
                Polis = p.Polis,
                CardNum = p.CardNum,
                FlatNum = p.FlatNum,
                HouseNum = p.HouseNum
            }).ToList();
        }
        public List<StreetDto> GetAllStreets()
        {
            return db.Patients.GetAllStreets()
                .Select(s => new StreetDto
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
        }
        public void AddPatient(PatientDto dto)
        {
            // 1. Вызов бизнес-функции проверки СНИЛС
            if (!SnilsValidator.IsValid(dto.Snils, out string error))
                throw new ArgumentException(error);

            // 2. Бизнес-правило: проверка уникальности
            if (db.Patients.GetAll().Any(p => p.Snils == dto.Snils))
                throw new InvalidOperationException("Пациент с таким СНИЛС уже зарегистрирован.");

            // 3. Маппинг DTO -> Entity и сохранение через DAL
            var entity = new Patient
            {
                Snils = dto.Snils,
                Fio = dto.Fio,
                Pol = dto.Pol,
                Birthdate = dto.Birthdate,
                Streetid = dto.StreetId,
                Workplace = dto.Workplace,
                Polis = dto.Polis,
                CardNum = dto.CardNum,
                FlatNum = dto.FlatNum,
                HouseNum = dto.HouseNum
            };

            db.Patients.Add(entity);
            db.Save(); // SaveChanges через UnitOfWork
        }

        public void UpdatePatient(PatientDto dto)
        {
            var entity = db.Patients.GetBySnils(dto.Snils)
                ?? throw new KeyNotFoundException("Пациент не найден.");

            entity.Fio = dto.Fio;
            entity.Pol = dto.Pol;
            entity.Birthdate = dto.Birthdate;
            entity.Streetid = dto.StreetId;
            entity.Workplace = dto.Workplace;
            entity.Polis = dto.Polis;
            entity.CardNum = dto.CardNum;
            entity.FlatNum = dto.FlatNum;
            entity.HouseNum = dto.HouseNum;

            db.Patients.Update(entity);
            db.Save();
        }

        public void DeletePatient(string snils)
        {
            db.Patients.Delete(snils);
            db.Save();
        }
    }
}
