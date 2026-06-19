using Dapper;
using etrakbe.Common.Utility;
using etrakbe.DAL.Connection;
using etrakbe.DAL.IRepositories;
using etrakbe.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace etrakbe.DAL.Repositories
{
    public class MergeUserRepository : IMergeUserRepository
    {
        private readonly DataContext _context;

        public MergeUserRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserMergeCandidateDto>> GetCandidatesAsync(string orgId)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                SELECT 
                    u.id AS Id, 
                    CONCAT(u.firstName, ' ', u.lastName, ' - ', u.email, ' - ', u.masterPassNumber) AS Name 
                FROM dbo.users u
                JOIN dbo.users_organizations uo ON uo.usersid = u.id
                WHERE uo.organizationsid = @OrgId 
                    AND u.status <> 'Deleted' 
                    AND u.firstName <> 'Property Account'
                ORDER BY u.lastName;";
            return await connection.QueryAsync<UserMergeCandidateDto>(sql, new { OrgId = orgId });
        }

        public async Task<User> GetRawUserDetailAsync(string userId)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                SELECT u.*, 
                       (SELECT TOP 1 CONCAT(rt.id, ' - ', rt.name) 
                        FROM dbo.residenttypes rt 
                        WHERE rt.id = (SELECT TOP 1 residentypesid 
                                        FROM dbo.users_residenttypes 
                                        WHERE usersid = u.id)) AS ResidentType,
                       (SELECT TOP 1 CONCAT(id, ' - ', firstName, ' ', lastName) 
                        FROM dbo.users 
                        WHERE id = u.userLead) AS UserLeadName
                FROM dbo.users u
                WHERE u.id = @UserId;";
            
            var row = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { UserId = userId });
            if (row == null) return null;

            var user = new User
            {
                id = (string)row.id,
                ProfilePicture = (string)row.profilePicture,
                FirstName = (string)row.firstName,
                LastName = (string)row.lastName,
                Email = (string)row.email,
                PhoneNumber = (string)row.phoneNumber,
                Address1 = (string)row.address1,
                Address2 = (string)row.address2,
                City = (string)row.city,
                State = (string)row.state,
                ZipCode = (string)row.zipCode,
                BirthDate = (DateTime?)row.birthDate,
                Gender = (string)row.gender,
                Status = (string)row.status,
                MasterPassNumber = (string)row.masterPassNumber,
                ResidentKey = (string)row.residentKey,
                ResidentContactKey = (string)row.residentContactKey,
                AdminOrganization = (string)row.companyCode,
                RosterNote = (string)row.rosterNote,
                EmergancyContactName = (string)row.emergancyContactName,
                EmergancyContactPhone = (string)row.emergancyContactPhone,
                CheckInNote = (string)row.checkInNote,
                UserLead = (string)row.UserLeadName,
                ProfilePictureUplodId = row.profilePictureUplodId != null ? (int)row.profilePictureUplodId : 0
            };

            user.FormattedTypes = (string)row.ResidentType;
            return user;
        }

        public async Task<string> CheckVmsStatusAsync(string residentContactKey)
        {
            if (string.IsNullOrEmpty(residentContactKey)) return "";
            try
            {
                using var connection = _context.CreateConnection();
                var sql = @"
                    SELECT ISNULL(COUNT(ResidentContactKey), 0) AS ResidentContactCount
                    FROM dbo.ResidentContact rc
                    WHERE rc.ResidentContactKey = @ResidentContactKey";
                var count = await connection.ExecuteScalarAsync<int>(sql, new { ResidentContactKey = residentContactKey });
                return count > 0 ? "In VMS" : "Not In VMS";
            }
            catch
            {
                return "";
            }
        }
    }
}
