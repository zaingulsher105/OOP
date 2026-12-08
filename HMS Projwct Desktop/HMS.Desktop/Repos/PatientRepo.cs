using HMS.Desktop.Models;
using HMS.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.IO;

namespace HMS.Desktop.Repos
{
    /// <summary>
    /// File-based repository for persisting patient records.
    /// </summary>
    public class PatientRepo
    {
        private readonly string filePath;

        public PatientRepo()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Patients Data.txt"))
        {
        }

        public PatientRepo(string customFilePath)
        {
            filePath = customFilePath;
        }

        public void SaveInFile(PatientModel patient)
        {
            try
            {
                using (StreamWriter stream = new StreamWriter(filePath, true))
                {
                    stream.WriteLine(patient.ToString());
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("PatientRepo.SaveInFile", ex);
                throw;
            }
        }

        public List<PatientModel> GetPatientsFromFile()
        {
            List<PatientModel> patientsList = new List<PatientModel>();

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
                                patientsList.Add(new PatientModel(
                                    parts[0].Trim(),
                                    age,
                                    parts[2].Trim(),
                                    parts[3].Trim(),
                                    parts[4].Trim()));
                            }
                            else
                            {
                                Logger.Log($"Skipped malformed patient record: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("PatientRepo.GetPatientsFromFile", ex);
            }

            return patientsList;
        }

        public void SaveAllInFile(List<PatientModel> patientsList)
        {
            try
            {
                using (StreamWriter stream = new StreamWriter(filePath, false))
                {
                    for (int i = 0; i < patientsList.Count; i++)
                    {
                        stream.WriteLine(patientsList[i].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("PatientRepo.SaveAllInFile", ex);
                throw;
            }
        }
    }
}
