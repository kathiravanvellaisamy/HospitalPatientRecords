using HospitalPatientRecords.Dto;
using HospitalPatientRecords.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPatientRecords.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalController : ControllerBase
    {
        private readonly IPatientRepository _patientRepository;

        public HospitalController(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        [HttpGet("GetAllPatients")]
        public IActionResult GetAllPatient()
        {
            var patients = _patientRepository.GetAllPatients();
            return Ok(patients);
        }

        [HttpPost("AddPatient")]
        public IActionResult AddPatient([FromBody] PatientDto patient)
        {
            var result = _patientRepository.AddPatient(patient);
            return Ok(result);
        }
    }
}
