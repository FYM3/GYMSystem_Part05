using GYMSystem_Part05.Entites;
using GYMSystem_Part05.ViewModels.Member;

namespace GYMSystem_Part05.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
