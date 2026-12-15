using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{

    public class GetWorkerChatAdminDto
    {
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public GetUserDto Admin { get; set; }
    }
    public class GetWorkerChatMembersDto
    {
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public GetUserDto Member { get; set; }
    }
}
