namespace SurgeryStatusBoard.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    public class HallRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public DateTime EnterHallTime { get; set; }
    }

    public class OperationRoomRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public DateTime EnterRoomTime { get; set; }
    }

    public class SurgeryFinishedRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public DateTime LeaveRoomTime { get; set; }
    }

    public class PatientStatusViewModel
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime EnterHallTime { get; set; }
        public string? RoomNumber { get; set; }
        public DateTime? EnterRoomTime { get; set; }
        public DateTime? LeaveRoomTime { get; set; }
        public string Status { get; set; } = "待手术";
        
        public bool ShouldDisplay => Status != "手术完成" || 
            (LeaveRoomTime.HasValue && DateTime.Now - LeaveRoomTime.Value <= TimeSpan.FromMinutes(5));
    }
}
