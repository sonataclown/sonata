using Microsoft.EntityFrameworkCore;
using PolesSUHealthManager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace PolesSUHealthManager.Services
{
    public static class DataExportService
    {
        public static void ExportToJson(List<Student> students, string filePath)
        {
            try
            {
                var exportData = new
                {
                    ExportDate = DateTime.Now,
                    University = "Полесский государственный университет",
                    StudentsCount = students.Count,
                    Students = students.Select(s => new
                    {
                        s.StudentId,
                        s.FirstName,
                        s.LastName,
                        s.GroupName,
                        s.Faculty,
                        DateOfBirth = s.DateOfBirth.ToString("yyyy-MM-dd"),
                        Age = DateTime.Now.Year - s.DateOfBirth.Year,
                        HealthRecords = s.HealthRecords.Select(hr => new
                        {
                            RecordDate = hr.RecordDate.ToString("yyyy-MM-dd"),
                            hr.Height,
                            hr.Weight,
                            BloodPressure = $"{hr.BloodPressureSystolic}/{hr.BloodPressureDiastolic}",
                            hr.HeartRate,
                            hr.HealthGroup,
                            ChronicDiseases = hr.ChronicDiseases ?? "",
                            Notes = hr.Notes ?? ""
                        }).ToList(),
                        FitnessRecords = s.FitnessRecords.Select(fr => new
                        {
                            RecordDate = fr.RecordDate.ToString("yyyy-MM-dd"),
                            Running100m = fr.Running100m,
                            PullUps = fr.PullUps,
                            PushUps = fr.PushUps,
                            Squats = fr.Squats,
                            LongJump = fr.LongJump,
                            Swimming100m = fr.Swimming100m,
                            Running1000m = fr.Running1000m,
                            FitnessGroup = fr.FitnessGroup ?? "",
                            Notes = fr.Notes ?? ""
                        }).ToList()
                    }).ToList()
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string json = JsonSerializer.Serialize(exportData, options);
                File.WriteAllText(filePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта в JSON: {ex.Message}", ex);
            }
        }

        public static void ExportToCsv(List<Student> students, string filePath)
        {
            try
            {
                var lines = new List<string>();

                // Заголовок
                lines.Add("ID;Фамилия;Имя;Группа;Факультет;ДатаРождения;Возраст;ПоследнийМедОсмотр;ГруппаЗдоровья;ИМТ;ПоследнееФизТестирование;ФизкультурнаяГруппа");

                foreach (var student in students)
                {
                    var lastHealthRecord = student.HealthRecords.OrderByDescending(hr => hr.RecordDate).FirstOrDefault();
                    var lastFitnessRecord = student.FitnessRecords.OrderByDescending(fr => fr.RecordDate).FirstOrDefault();

                    double? bmi = null;
                    if (lastHealthRecord?.Height > 0 && lastHealthRecord?.Weight > 0)
                    {
                        double heightInMeters = (double)lastHealthRecord.Height / 100;
                        bmi = Math.Round((double)lastHealthRecord.Weight / (heightInMeters * heightInMeters), 2);
                    }

                    lines.Add($"{student.StudentId};{EscapeCsv(student.LastName)};{EscapeCsv(student.FirstName)};" +
                             $"{EscapeCsv(student.GroupName)};{EscapeCsv(student.Faculty)};{student.DateOfBirth:dd.MM.yyyy};" +
                             $"{DateTime.Now.Year - student.DateOfBirth.Year};{lastHealthRecord?.RecordDate:dd.MM.yyyy};" +
                             $"{EscapeCsv(lastHealthRecord?.HealthGroup)};{bmi?.ToString() ?? "—"};" +
                             $"{lastFitnessRecord?.RecordDate:dd.MM.yyyy};{EscapeCsv(lastFitnessRecord?.FitnessGroup)}");
                }

                File.WriteAllLines(filePath, lines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта в CSV: {ex.Message}", ex);
            }
        }

        public static void ExportFitnessData(List<FitnessRecord> records, string filePath)
        {
            try
            {
                var lines = new List<string>();

                // Заголовок
                lines.Add("Дата;Студент;Группа;Бег100м;Подтягивания;Отжимания;Приседания;ПрыжокВДлину;Плавание100м;Бег1000м;ФизкультурнаяГруппа;Примечания");

                foreach (var record in records.OrderBy(r => r.Student.LastName).ThenBy(r => r.RecordDate))
                {
                    lines.Add($"{record.RecordDate:dd.MM.yyyy};{EscapeCsv(record.Student.FullName)};{EscapeCsv(record.Student.GroupName)};" +
                             $"{record.Running100m?.ToString("F1") ?? "—"};{record.PullUps?.ToString() ?? "—"};" +
                             $"{record.PushUps?.ToString() ?? "—"};{record.Squats?.ToString() ?? "—"};" +
                             $"{record.LongJump?.ToString("F2") ?? "—"};{record.Swimming100m?.ToString("F1") ?? "—"};" +
                             $"{record.Running1000m?.ToString("F1") ?? "—"};{EscapeCsv(record.FitnessGroup)};{EscapeCsv(record.Notes)}");
                }

                File.WriteAllLines(filePath, lines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта данных физподготовки: {ex.Message}", ex);
            }
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            // Экранируем точку с запятой и кавычки
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        public static bool ImportFromJson(string filePath, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                // В реальном приложении здесь была бы логика импорта
                // Пока возвращаем заглушку
                errorMessage = "Функция импорта находится в разработке";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Ошибка импорта: {ex.Message}";
                return false;
            }
        }

        public static void CreateBackup(string backupDirectory)
        {
            try
            {
                if (!Directory.Exists(backupDirectory))
                    Directory.CreateDirectory(backupDirectory);

                using (var context = new PolesSUHealthManager.Data.AppDbContext())
                {
                    var students = context.Students
                        .Include(s => s.HealthRecords)
                        .Include(s => s.FitnessRecords)
                        .ToList();

                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string jsonFile = Path.Combine(backupDirectory, $"backup_{timestamp}.json");
                    string csvFile = Path.Combine(backupDirectory, $"backup_{timestamp}.csv");

                    ExportToJson(students, jsonFile);
                    ExportToCsv(students, csvFile);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания бэкапа: {ex.Message}", ex);
            }
        }
    }
}