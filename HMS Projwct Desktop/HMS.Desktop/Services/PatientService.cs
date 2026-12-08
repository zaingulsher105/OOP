using HMS.Desktop.Models;
using HMS.Desktop.Repos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HMS.Desktop.Services
{
    /// <summary>
    /// Business logic service for patient operations and billing calculation.
    /// </summary>
    public class PatientService
    {
        public const double DailyRoomRate = 2000.0;

        private readonly PatientRepo patientRepo;
        private readonly List<PatientModel> patientsList;

        public PatientService()
            : this(new PatientRepo())
        {
        }

        public PatientService(PatientRepo repo)
        {
            patientRepo = repo;
            patientsList = patientRepo.GetPatientsFromFile();
        }

        public void AddPatient(PatientModel patient)
        {
            patientsList.Add(patient);
            patientRepo.SaveInFile(patient);
        }

        public List<PatientModel> GetAllPatients()
        {
            return patientsList;
        }

        public PatientModel SearchPatient(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            string target = name.Trim();
            for (int i = 0; i < patientsList.Count; i++)
            {
                if (string.Equals(patientsList[i].Name, target, StringComparison.OrdinalIgnoreCase))
                {
                    return patientsList[i];
                }
            }

            return null;
        }

        public List<PatientModel> FilterPatients(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<PatientModel>(patientsList);
            }

            string q = query.Trim();
            return patientsList
                .Where(p =>
                    p.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Disease.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.PhoneNumber.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Address.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public bool UpdatePatient(string oldName, PatientModel newPatient)
        {
            for (int i = 0; i < patientsList.Count; i++)
            {
                if (string.Equals(patientsList[i].Name, oldName, StringComparison.OrdinalIgnoreCase))
                {
                    patientsList[i] = newPatient;
                    patientRepo.SaveAllInFile(patientsList);
                    return true;
                }
            }

            return false;
        }

        public bool DeletePatient(string name)
        {
            for (int i = 0; i < patientsList.Count; i++)
            {
                if (string.Equals(patientsList[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    patientsList.RemoveAt(i);
                    patientRepo.SaveAllInFile(patientsList);
                    return true;
                }
            }

            return false;
        }

        public int CountPatients()
        {
            return patientsList.Count;
        }

        public void SortPatients()
        {
            patientsList.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            patientRepo.SaveAllInFile(patientsList);
        }

        public double CalculateRoomCharges(int days)
        {
            return days * DailyRoomRate;
        }

        public double CalculateTotalBill(int days, double doctorFee, double medicineCost)
        {
            return CalculateRoomCharges(days) + doctorFee + medicineCost;
        }
    }
}
