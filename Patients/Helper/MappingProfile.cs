using AutoMapper;
using Patients.DTo.AppointmentDTo;
using Patients.DTo.DoctorDTo;
using Patients.DTo.DoctorServiceDTO;
using Patients.DTo.InvoicDTO;
using Patients.DTo.MedicalRecordDTo;
using Patients.DTo.PatientDTO;
using Patients.DTo.ScheduleDTO;
using Patients.DTo.ServiceDTO;
using Patients.DTo.TimeoffsDTO;
using Patients.Models;

namespace Patients.Helper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Patient, PatientDto>().
                ForMember(x => x.UserName, y => y.MapFrom(z => z.User.UserName));
            CreateMap<PatientDto, Patient>();
            CreateMap<AppointmentDto, Appointment>();
            CreateMap<Appointment, AppointmentDto>();
            CreateMap<Patient, CreatePatientDto>();
            CreateMap<CreatePatientDto, Patient>().
                ForMember(dest => dest.UserId, opt => opt.Ignore());

            CreateMap<Doctor, DoctorDto>().
                ForMember(x => x.UserName, y => y.MapFrom(z => z.User.UserName));
            CreateMap<DoctorDto, Doctor>();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<DoctorSchedule, ScheduleDto>().
                ForMember(x => x.UserName, y => y.MapFrom(z => z.User.UserName))
                .ForMember(x => x.DoctorName, y => y.MapFrom(z => z.Doctor.Name));
            CreateMap<CreateScheduleDto, DoctorSchedule>().
                  ForMember(dest => dest.StartTime,opt => opt.MapFrom(src => TimeSpan.Parse(src.StartTime)))
                 .ForMember(dest => dest.EndTime,opt => opt.MapFrom(src => TimeSpan.Parse(src.EndTime)));
            CreateMap<UpdateScheduleDto, DoctorSchedule>().
                  ForMember(dest => dest.StartTime,opt => opt.MapFrom(src => TimeSpan.Parse(src.StartTime)))
                 .ForMember(dest => dest.EndTime,opt => opt.MapFrom(src => TimeSpan.Parse(src.EndTime)));
            CreateMap<DoctorTimeoff, TimeoffsDto>().
                  ForMember(x => x.UserName, y => y.MapFrom(z => z.User.UserName))
                 .ForMember(x => x.DoctorName, y => y.MapFrom(z => z.Doctor.Name));
            CreateMap<CreateTimeoffsDto, DoctorTimeoff>();
            CreateMap<UpdateTimeoffsDto, DoctorTimeoff>();
            CreateMap<Service, ServiceDto>().
                ForMember(x => x.UserName, y => y.MapFrom(z => z.User.UserName));
            CreateMap<CreateServiceDto, Service>();
            CreateMap<CreateDoctorServiceDto, DoctorService>();
            CreateMap<DoctorService, DoctorServiceDto>().
                 ForMember( x => x.DoctorName,y => y.MapFrom(z => z.Doctor.Name))
                .ForMember(x => x.ServiceName,y => y.MapFrom(z => z.Service.Name));
            CreateMap<Appointment, AppointmentDto>().
                 ForMember(x => x.ServiceName,y => y.MapFrom(z => z.DoctorService.Service.Name)).
                 ForMember(x => x.PatientName,y => y.MapFrom(z => z.Patient.Name)).
                 ForMember(x => x.DoctorName,y => y.MapFrom(z => z.DoctorService.Doctor.Name));
            CreateMap<CreateAppointmentDto, Appointment>();
            CreateMap<Invoice, InvoicDto>().
                ForMember(x => x.DoctorName, y => y.MapFrom(z => z.Appointment.DoctorService.Doctor.Name)).
                ForMember(x => x.PatientName, y => y.MapFrom(z => z.Appointment.Patient.Name)).
                ForMember(x=>x.ServiceName,y=>y.MapFrom(z=>z.Appointment.DoctorService.Service.Name));
            CreateMap<MedicalRecord, MedicalRecordDto>().
                 ForMember(x => x.DoctorName, y => y.MapFrom(z => z.Appointment.DoctorService.Doctor.Name)).
                  ForMember(x => x.PatientName, y => y.MapFrom(z => z.Appointment.Patient.Name));
            CreateMap<CreateMedicalRecordDto, MedicalRecord>();


        }
    }
}
