using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class AddChatMemberDto
    {
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
    }
    public class UpdateChatMemberStatusDto
    {
        public int Id { get; set; }
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class GetWorkerChatMembersDto
    {
        public int Id { get; set; }
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public GetUserDto Member { get; set; }
        public bool IsAdmin { get; set; }
    }
}
