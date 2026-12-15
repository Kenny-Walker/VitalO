using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class ComplaintService : IComplaintService
    {
        IComplaintRepo _complaintRepo;
        private IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public ComplaintService(IComplaintRepo complaintRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _complaintRepo = complaintRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> FileComplaint(FileComplaintDto fileComplaint)
        {
            var user = await _userRepo.GetAsync(x => x.Id == fileComplaint.UserId);
            if (user == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid User",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Complaints\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (fileComplaint.File != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(fileComplaint.File.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(fileComplaint.File.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await fileComplaint.File.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var complaint = new Complaint()
            {
                UserId = fileComplaint.UserId,
                Details = fileComplaint.Details,
                File = imagePath,
            };
            await _complaintRepo.CreateAsync(complaint);
            var notification = new Notification()
            {
                UserId = fileComplaint.UserId,
                EntityId = complaint.Id,
                Entity = Entities.Enums.EntityType.Complaint,
                Details = $"New Complaint by {user.FirstName} {user.LastName}",

            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Compalint Filed",
                Success = true
            };
        }

        public async Task<ComplaintResponse> GetAllComplaints()
        {
            var complaint = await _complaintRepo.GetAllComplaints();
            if (complaint == null)
            {
                return new ComplaintResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Complaints",
                    Success = false
                };
            }
            var ComplaintList = new List<GetComplaintDto>();
            foreach (var x in complaint) ComplaintList.Add(GetComplaintDetails(x));
            return new ComplaintResponse
            {
                Data = ComplaintList,
                Success = true,
                Message = "Complaints Retrieved"
            };
        }

        public async Task<ComplaintResponse> GetComplaintsByUserId(int userId)
        {
            var complaint = await _complaintRepo.GetComplaintsByUserId(userId);
            if (complaint == null)
            {
                return new ComplaintResponse()
                {
                    Data = null,
                    Message = "Customer does not have any complaints",
                    Success = false
                };
            }
            var ComplaintList = new List<GetComplaintDto>();
            foreach (var x in complaint) ComplaintList.Add(GetComplaintDetails(x));
            return new ComplaintResponse
            {
                Data = ComplaintList,
                Success = true,
                Message = "Complaints Retrieved"
            };
        }

        public async Task<BaseResponse> ResolveComplaint(ResolveComplaintDto resolveComplaint)
        {
            var complaint = await _complaintRepo.GetComplaint(resolveComplaint.Id);
            if(complaint == null)
            {
                return new BaseResponse()
                {
                    Message = "Complaint does not exist",
                    Success = false
                };
            }
            complaint.isResolved = true;
            await _complaintRepo.UpdateAsync(complaint);
            var notification = new Notification()
            {
                UserId = complaint.UserId,
                EntityId = complaint.Id,
                Entity = Entities.Enums.EntityType.Complaint,
                Details = $"Your complaint of {complaint.Details} has been resolved",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Complaint Resolved",
                Success = true
            };
        }
        public GetComplaintDto GetComplaintDetails(Complaint c)
        {
            return new GetComplaintDto()
            {
                Id = c.Id,
                UserId = c.UserId,
                Details = c.Details,
                File = c.File,
                Date = c.Date,
                isResolved = c.isResolved,
                Customer = new GetCustomerDto()
                {
                    Id = c.Customer.Id,
                    Status = c.Customer.Status,
                    NIN = c.Customer.NIN,
                    User = new GetUserDto()
                    {
                        Id = c.Customer.User.Id,
                        FirstName = c.Customer.User.FirstName,
                        LastName = c.Customer.User.LastName,
                        Email = c.Customer.User.Email,
                        Picture = c.Customer.User.Picture,
                        PhoneNumber = c.Customer.User.PhoneNumber,
                    }
                }
            };
        }

        public async Task<BaseResponse> CancelComplaint(int Id)
        {
            var complaint = await _complaintRepo.GetComplaint(Id);
            if (complaint == null)
            {
                return new BaseResponse()
                {
                    Message = "Complaint does not exist",
                    Success = false
                };
            }
            complaint.IsDeleted = true;
            await _complaintRepo.DeleteAsync(complaint);
            var notification = new Notification()
            {
                UserId = complaint.UserId,
                EntityId = complaint.Id,
                Entity = Entities.Enums.EntityType.Complaint,
                Details = $"Your complaint of {complaint.Details} has been cancelled",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Complaint Cancelled",
                Success = true
            };
        }
    }
}
