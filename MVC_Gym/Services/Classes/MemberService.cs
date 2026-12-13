using AutoMapper;
using GymManagementG04.Repositories.Interfaces;
using GymManagementG04.Services.Interfaces;
using GymManagementG04.ViewModels.Members;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Members;

namespace GymManagementG04.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMembershipRepositories _membershipRepo;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;
        private const string PhotosFolder = "MembersPictures";

        public MemberService(
            IMemberRepository memberRepo,
            IMembershipRepositories membershipRepo,
            IAttachmentService attachmentService,
            IMapper mapper)
        {
            _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.PhoneNumber == model.Phone, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);
            if (string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.Photo = photo;

            var result = await _memberRepo.AddAsync(member, ct);
            if (result == 0)
                _attachmentService.Delete(photo, PhotosFolder);

            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(id, ct);
        }
    }
}