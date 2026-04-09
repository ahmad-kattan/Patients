namespace Patients.DTo.DoctorServiceDTO
{
    public class DoctorServiceDto
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public string DoctorName { get; set; }

        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
    }
}
