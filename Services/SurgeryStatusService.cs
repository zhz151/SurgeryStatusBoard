using Microsoft.EntityFrameworkCore;
using SurgeryStatusBoard.Data;
using SurgeryStatusBoard.Models;

namespace SurgeryStatusBoard.Services
{
    public class SurgeryStatusService
    {
        private readonly AppDbContext _context;

        public SurgeryStatusService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PatientStatusViewModel>> GetPatientStatusAsync()
        {
            var query = from patient in _context.Patients
                        join hall in _context.HallRecords on patient.Id equals hall.PatientId
                        let operationRoom = _context.OperationRoomRecords
                            .FirstOrDefault(or => or.PatientId == patient.Id)
                        let finishedRecord = _context.SurgeryFinishedRecords
                            .FirstOrDefault(sf => sf.PatientId == patient.Id)
                        select new PatientStatusViewModel
                        {
                            PatientId = patient.Id,
                            Name = patient.Name,
                            Gender = patient.Gender,
                            Age = patient.Age,
                            EnterHallTime = hall.EnterHallTime,
                            RoomNumber = operationRoom != null ? operationRoom.RoomNumber : null,
                            EnterRoomTime = operationRoom != null ? operationRoom.EnterRoomTime : null,
                            LeaveRoomTime = finishedRecord != null ? finishedRecord.LeaveRoomTime : null,
                            Status = finishedRecord != null ? "手术完成" : 
                                    operationRoom != null ? "手术中" : "待手术"
                        };

            var result = await query.ToListAsync();
            return result.Where(p => p.ShouldDisplay)
                        .OrderBy(p => p.EnterHallTime)
                        .ToList();
        }

        public async Task AddPatientToHall(Patient patient, DateTime enterTime)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            var hallRecord = new HallRecord
            {
                PatientId = patient.Id,
                EnterHallTime = enterTime
            };
            _context.HallRecords.Add(hallRecord);
            await _context.SaveChangesAsync();
        }

        public async Task AddToOperationRoom(int patientId, string roomNumber, DateTime enterTime)
        {
            var record = new OperationRoomRecord
            {
                PatientId = patientId,
                RoomNumber = roomNumber,
                EnterRoomTime = enterTime
            };
            _context.OperationRoomRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task AddSurgeryFinished(int patientId, DateTime leaveTime)
        {
            var record = new SurgeryFinishedRecord
            {
                PatientId = patientId,
                LeaveRoomTime = leaveTime
            };
            _context.SurgeryFinishedRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task<List<PatientStatusViewModel>> GetWaitingPatientsAsync()
        {
            var allPatients = await GetPatientStatusAsync();
            return allPatients.Where(p => p.Status == "待手术").ToList();
        }

        public async Task<List<PatientStatusViewModel>> GetOperatingPatientsAsync()
        {
            var allPatients = await GetPatientStatusAsync();
            return allPatients.Where(p => p.Status == "手术中").ToList();
        }
    }
}
