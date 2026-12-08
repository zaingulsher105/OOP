using HMS.Desktop.Models;
using HMS.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.IO;

namespace HMS.Desktop.Repos
{
    /// <summary>
    /// File-based repository for persisting doctor records.
    /// </summary>
    public class DoctorRepo
    {
        private readonly string filePath;

        public DoctorRepo()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Doctors Data.txt"))
        {

        public DoctorRepo(string customFilePath)
        {
            filePath = customFilePath;
        }

        public void SaveInFile(DoctorModel doctor)
        {
            try
            {
                using (StreamWriter stream = new StreamWriter(filePath, true))
                {
                    stream.WriteLine(doctor.ToString());
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("DoctorRepo.SaveInFile", ex);
                throw;
            }
        }

        public List<DoctorModel> GetDoctorsFromFile()
        {
            List<DoctorModel> doctorsList = new List<DoctorModel>();

            try
            {
                if (File.Exists(filePath))
                {
                    using (StreamReader stream = new StreamReader(filePath))
                    {
                        string line;
                        while ((line = stream.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line))
                            {
                                continue;
                            }

                            string[] parts = line.Split(',');
                            if (parts.Length == 5 && int.TryParse(parts[1].Trim(), out int age))
                            {
                                doctorsList.Add(new DoctorModel(
                                    parts[0].Trim(),
                                    age,
                                    parts[2].Trim(),
                                    parts[3].Trim(),
                                    parts[4].Trim()));
                            }
                            else
                            {
                                Logger.Log($"Skipped malformed doctor record: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("DoctorRepo.GetDoctorsFromFile", ex);
            }

            return doctorsList;
        }

        public void SaveAllInFile(List<DoctorModel> doctorsList)
        {
            try
            {
                using (StreamWriter stream = new StreamWriter(filePath, false))
                {
                    for (int i = 0; i < doctorsList.Count; i++)
                    {
                        stream.WriteLine(doctorsList[i].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("DoctorRepo.SaveAllInFile", ex);
                throw;
            }
        }
    }
}
