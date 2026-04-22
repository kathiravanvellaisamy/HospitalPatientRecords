using HospitalPatientRecords.Dto;
using HospitalPatientRecords.Models;

namespace HospitalPatientRecords.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly ApplicationDBContext _context;
        public PatientRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public List<Patients> GetAllPatients()

        {
            return _context.Patients.ToList();

        }

        public string AddPatient(PatientDto patient)
        {
            _context.Patients.Add(new Patients
            {
                PatientName = patient.PatientName,
                Age = patient.Age,
                Disease = patient.Disease,
                DoctorAssigned = patient.DoctorAssigned,

                DateOfAdmission = patient.DateOfAdmission
            });

            _context.SaveChanges();
            return "Patient Added Successfully";
        }
    }
}
