using GymManagementG04.ViewModels.Members;
using MVC_Gym.ViewModels.Members;

namespace GymManagementG04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default);
    }
}