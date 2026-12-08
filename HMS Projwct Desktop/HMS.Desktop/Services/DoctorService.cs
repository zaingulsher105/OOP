using HMS.Desktop.Models;
using HMS.Desktop.Repos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HMS.Desktop.Services
{
    /// <summary>
    /// Business logic service for doctor operations.
    /// </summary>
    public class DoctorService
    {
        private readonly DoctorRepo doctorRepo;
        private readonly List<DoctorModel> doctorsList;

        public DoctorService()
            : this(new DoctorRepo())
        {
        }

        public DoctorService(DoctorRepo repo)
        {
            doctorRepo = repo;
            doctorsList = doctorRepo.GetDoctorsFromFile();
        }

        public void AddDoctor(DoctorModel doctor)
        {
            doctorsList.Add(doctor);
            doctorRepo.SaveInFile(doctor);
        }

        public List<DoctorModel> GetAllDoctors()
        {
            return doctorsList;
        }

        public DoctorModel SearchDoctor(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            string target = name.Trim();
            for (int i = 0; i < doctorsList.Count; i++)
            {
                if (string.Equals(doctorsList[i].Name, target, StringComparison.OrdinalIgnoreCase))
                {
                    return doctorsList[i];
                }
            }

            return null;
        }

        public List<DoctorModel> FilterDoctors(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<DoctorModel>(doctorsList);
            }

            string q = query.Trim();
            return doctorsList
                .Where(d =>
                    d.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    d.Specialization.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    d.PhoneNumber.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    d.Address.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public bool UpdateDoctor(string oldName, DoctorModel newDoctor)
        {
            for (int i = 0; i < doctorsList.Count; i++)
            {
                if (string.Equals(doctorsList[i].Name, oldName, StringComparison.OrdinalIgnoreCase))
                {
                    doctorsList[i] = newDoctor;
                    doctorRepo.SaveAllInFile(doctorsList);
                    return true;
                }
            }

            return false;
        }

        public bool DeleteDoctor(string name)
        {
            for (int i = 0; i < doctorsList.Count; i++)
            {
                if (string.Equals(doctorsList[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    doctorsList.RemoveAt(i);
                    doctorRepo.SaveAllInFile(doctorsList);
                    return true;
                }
            }

            return false;
        }

        public int CountDoctors()
        {
            return doctorsList.Count;
        }

        public void SortDoctors()
        {
            doctorsList.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            doctorRepo.SaveAllInFile(doctorsList);
        }
    }
}
