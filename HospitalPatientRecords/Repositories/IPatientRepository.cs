using HospitalPatientRecords.Dto;
using HospitalPatientRecords.Models;

namespace HospitalPatientRecords.Repositories
{
    public interface IPatientRepository
    {
       List<Patients> GetAllPatients();

        string AddPatient(PatientDto patient);
    }
}
