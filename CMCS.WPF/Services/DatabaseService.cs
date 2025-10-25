using Microsoft.EntityFrameworkCore;
using CMCS.WPF.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CMCS.WPF.Services
{
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        private static readonly object _lock = new object();
        private readonly AppDbContext _context;

        private DatabaseService()
        {
            _context = new AppDbContext();
        }

        public static DatabaseService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseService();
                        }
                    }
                }
                return _instance;
            }
        }

        public AppDbContext Context => _context;

        public void InitializeDatabase()
        {
            try
            {
                Debug.WriteLine("[CMCS] Initializing database...");
                _context.Database.EnsureCreated();
                Debug.WriteLine("[CMCS] Database created/verified");

                SeedDefaultUsers();
                Debug.WriteLine("[CMCS] Database initialization complete");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[CMCS] Database initialization error: {ex.Message}");
                throw;
            }
        }

        private void SeedDefaultUsers()
        {
            if (!_context.Users.Any())
            {
                Debug.WriteLine("[CMCS] Seeding default users...");

                var users = new List<User>
                {
                    new User
                    {
                        FirstName = "John",
                        LastName = "Lecturer",
                        Email = "lecturer@cmcs.com",
                        PasswordHash = HashPassword("password123"),
                        Role = "Lecturer",
                        Department = "Computer Science"
                    },
                    new User
                    {
                        FirstName = "Sarah",
                        LastName = "Coordinator",
                        Email = "coordinator@cmcs.com",
                        PasswordHash = HashPassword("password123"),
                        Role = "Coordinator",
                        Department = "Academic Affairs"
                    },
                    new User
                    {
                        FirstName = "Michael",
                        LastName = "Manager",
                        Email = "manager@cmcs.com",
                        PasswordHash = HashPassword("password123"),
                        Role = "Manager",
                        Department = "Administration"
                    }
                };

                _context.Users.AddRange(users);
                _context.SaveChanges();

                Debug.WriteLine($"[CMCS] Seeded {users.Count} default users");
            }
            else
            {
                Debug.WriteLine($"[CMCS] Database already contains {_context.Users.Count()} users");
            }
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Claim> Claims { get; set; } = null!;
        public DbSet<Document> Documents { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=cmcs.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.Lecturer)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.LecturerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Claim)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}