using etrakbe.Model.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace etrakbe.DAL.IRepositories
{
    public interface IMergeUserRepository
    {
        Task<IEnumerable<UserMergeCandidateDto>> GetCandidatesAsync(string orgId);
        Task<User> GetRawUserDetailAsync(string userId);
        Task<string> CheckVmsStatusAsync(string residentContactKey);
    }
}
