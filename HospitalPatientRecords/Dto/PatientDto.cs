namespace HospitalPatientRecords.Dto
{
    public class PatientDto
    {
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }

        public string Disease { get; set; } = string.Empty;

        public string DoctorAssigned { get; set; } = string.Empty;

        public DateTime DateOfAdmission { get; set; }
    }
}
