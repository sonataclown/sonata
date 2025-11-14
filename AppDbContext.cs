using Microsoft.EntityFrameworkCore;
using PolesSUHealthManager.Models;
using System;
using System.Linq;

namespace PolesSUHealthManager.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<FitnessRecord> FitnessRecords { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PolesSUHealthManager;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация для Student
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.HasMany(s => s.HealthRecords)
                      .WithOne(hr => hr.Student)
                      .HasForeignKey(hr => hr.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(s => s.FitnessRecords)
                      .WithOne(fr => fr.Student)
                      .HasForeignKey(fr => fr.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфигурация для HealthRecord
            modelBuilder.Entity<HealthRecord>(entity =>
            {
                entity.HasKey(e => e.RecordId);
            });

            // Конфигурация для User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
            });

            // Конфигурация для FitnessRecord
            modelBuilder.Entity<FitnessRecord>(entity =>
            {
                entity.HasKey(e => e.FitnessRecordId);
            });
        }

        public void SeedTestData()
        {
            if (!Students.Any())
            {
                var students = new[]
                {
                    new Student { FirstName = "Анна", LastName = "Смирнова", GroupName = "ИТ-21", Faculty = "Информационных технологий", DateOfBirth = new DateTime(2002, 7, 12) },
                    new Student { FirstName = "Иван", LastName = "Петров", GroupName = "МЕД-22", Faculty = "Медицинский", DateOfBirth = new DateTime(2003, 3, 15) },
                    new Student { FirstName = "Мария", LastName = "Иванова", GroupName = "ЭКО-20", Faculty = "Экономический", DateOfBirth = new DateTime(2001, 11, 5) },
                    new Student { FirstName = "Алексей", LastName = "Сидоров", GroupName = "ИТ-21", Faculty = "Информационных технологий", DateOfBirth = new DateTime(2002, 5, 20) },
                    new Student { FirstName = "Екатерина", LastName = "Козлова", GroupName = "МЕД-22", Faculty = "Медицинский", DateOfBirth = new DateTime(2003, 8, 14) }
                };
                Students.AddRange(students);
                SaveChanges();
            }

            if (!Users.Any())
            {
                Users.Add(new User { Username = "admin", PasswordHash = "admin123", Role = "Admin" });
                Users.Add(new User { Username = "doctor", PasswordHash = "doctor123", Role = "Doctor" });

                var studentUsers = new[]
                {
                    new User { Username = "student1", PasswordHash = "student123", Role = "Student", StudentId = 1 },
                    new User { Username = "student2", PasswordHash = "student123", Role = "Student", StudentId = 2 },
                    new User { Username = "student3", PasswordHash = "student123", Role = "Student", StudentId = 3 },
                    new User { Username = "student4", PasswordHash = "student123", Role = "Student", StudentId = 4 },
                    new User { Username = "student5", PasswordHash = "student123", Role = "Student", StudentId = 5 }
                };
                Users.AddRange(studentUsers);
                SaveChanges();
            }

            if (!HealthRecords.Any())
            {
                var records = new[]
                {
                    new HealthRecord { StudentId = 1, RecordDate = DateTime.Now, Height = 170, Weight = 65,
                        BloodPressureSystolic = 120, BloodPressureDiastolic = 80, HeartRate = 70, HealthGroup = "Основная" },
                    new HealthRecord { StudentId = 2, RecordDate = DateTime.Now.AddDays(-30), Height = 180, Weight = 75,
                        BloodPressureSystolic = 130, BloodPressureDiastolic = 85, HeartRate = 75, HealthGroup = "Подготовительная" },
                    new HealthRecord { StudentId = 3, RecordDate = DateTime.Now.AddDays(-15), Height = 165, Weight = 55,
                        BloodPressureSystolic = 110, BloodPressureDiastolic = 70, HeartRate = 65, HealthGroup = "Основная" }
                };
                HealthRecords.AddRange(records);
                SaveChanges();
            }

            if (!FitnessRecords.Any())
            {
                var fitnessRecords = new[]
                {
                    new FitnessRecord { StudentId = 1, RecordDate = DateTime.Now.AddDays(-60),
                        Running100m = 14.5m, PullUps = 8, PushUps = 25, Squats = 50, LongJump = 3.80m,
                        Swimming100m = 85.2m, Running1000m = 245.0m, FitnessGroup = "Основная", Notes = "Хорошие результаты" },
                    new FitnessRecord { StudentId = 1, RecordDate = DateTime.Now.AddDays(-30),
                        Running100m = 14.2m, PullUps = 10, PushUps = 28, Squats = 55, LongJump = 3.85m,
                        Swimming100m = 82.5m, Running1000m = 240.0m, FitnessGroup = "Основная", Notes = "Улучшение результатов" },
                    new FitnessRecord { StudentId = 2, RecordDate = DateTime.Now.AddDays(-45),
                        Running100m = 13.8m, PullUps = 12, PushUps = 35, Squats = 60, LongJump = 4.10m,
                        Swimming100m = 78.0m, Running1000m = 230.0m, FitnessGroup = "Основная", Notes = "Отличная форма" },
                    new FitnessRecord { StudentId = 3, RecordDate = DateTime.Now.AddDays(-40),
                        Running100m = 16.2m, PullUps = 3, PushUps = 15, Squats = 35, LongJump = 3.20m,
                        Swimming100m = 95.0m, Running1000m = 280.0m, FitnessGroup = "Подготовительная", Notes = "Требуется улучшение" },
                    new FitnessRecord { StudentId = 4, RecordDate = DateTime.Now.AddDays(-20),
                        Running100m = 15.0m, PullUps = 6, PushUps = 22, Squats = 45, LongJump = 3.50m,
                        FitnessGroup = "Основная", Notes = "Стабильные показатели" }
                };
                FitnessRecords.AddRange(fitnessRecords);
                SaveChanges();
            }
        }
    }
}