using etrakbe.Model.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace etrakbe.Services.IServices
{
    public interface IMergeUserService
    {
        Task<IEnumerable<UserMergeCandidateDto>> GetCandidatesAsync(string orgId);
        Task<UserMergeDetailsDto> GetUserDetailsAsync(string userId);
        Task<bool> ExecuteMergeAsync(ExecuteMergeRequestDto request);
    }
}
