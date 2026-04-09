using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Patients.Models;

namespace Patients.Data
{
    public class ApplicationDbContext: IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        
        }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<DoctorService> DoctorServices { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<DoctorTimeoff> DoctorTimeoffs { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DoctorService>()
                .HasOne(x => x.Doctor)
                .WithMany(x => x.DoctorServices)
                .HasForeignKey(x => x.DoctorId);
            
            modelBuilder.Entity<DoctorService>()
                .HasOne(x => x.Service)
                .WithMany(x => x.doctorServices)
                .HasForeignKey(x => x.ServiceId);

            modelBuilder.Entity<MedicalRecord>()
                .HasOne(x => x.Appointment)
                .WithOne(x => x.MedicalRecord)
                .HasForeignKey<MedicalRecord>(x => x.AppointmentId);
            modelBuilder.Entity<Invoice>()
                .HasOne(x => x.Appointment)
                .WithOne(x => x.Invoice)
                .HasForeignKey<Invoice>(x => x.AppointmentId);

            modelBuilder.Entity<Invoice>()
            .Property(i => i.Amount)
            .HasColumnType("decimal(18,2)");


            modelBuilder.Entity<DoctorService>()
                .HasIndex(x => new { x.ServiceId, x.DoctorId }).IsUnique();

            //modelBuilder.Entity<Patient>()
            //     .HasOne(p => p.AppUser)
            //     .WithMany()
            //     .HasForeignKey(p => p.AppuserId);

            //modelBuilder.Entity<Doctor>()
            //    .HasOne(d => d.AppUser)
            //    .WithMany()
            //    .HasForeignKey(d => d.AppuserId);

           
        }




    }
}
