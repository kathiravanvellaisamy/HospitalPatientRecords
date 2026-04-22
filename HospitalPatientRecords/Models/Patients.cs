using System.ComponentModel.DataAnnotations;

namespace HospitalPatientRecords.Models
{
    public class Patients
    {
        [Key]
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }

        public string Disease { get; set; } = string.Empty;

        public string DoctorAssigned { get; set; } = string.Empty;

        public DateTime DateOfAdmission { get; set; }


    }
}
