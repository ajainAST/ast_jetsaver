using etrakbe.Common.Utility;
using etrakbe.DAL.IRepositories;
using etrakbe.Model.Entities;
using etrakbe.Services.IServices;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Transactions;
using NotesModel = etrakbe.Services.ViewModel.Notes.NotesModel;

namespace etrakbe.Services.Services
{
    public class MergeUserService : IMergeUserService
    {
        private readonly IMergeUserRepository _mergeUserRepository;
        private readonly IUserService _userService;
        private readonly IResidentTypesService _residentTypesService;
        private readonly IAzureBlobService _azureBlobService;
        private readonly IOrderService _orderService;
        private readonly IOrderDetailsService _orderDetailsService;
        private readonly IAccountCreditsService _accountCreditsService;

        public MergeUserService(
            IMergeUserRepository mergeUserRepository,
            IUserService userService,
            IResidentTypesService residentTypesService,
            IAzureBlobService azureBlobService,
            IOrderService orderService,
            IOrderDetailsService orderDetailsService,
            IAccountCreditsService accountCreditsService)
        {
            _mergeUserRepository = mergeUserRepository;
            _userService = userService;
            _residentTypesService = residentTypesService;
            _azureBlobService = azureBlobService;
            _orderService = orderService;
            _orderDetailsService = orderDetailsService;
            _accountCreditsService = accountCreditsService;
        }

        public async Task<IEnumerable<UserMergeCandidateDto>> GetCandidatesAsync(string orgId)
        {
            return await _mergeUserRepository.GetCandidatesAsync(orgId);
        }

        public async Task<UserMergeDetailsDto> GetUserDetailsAsync(string userId)
        {
            var user = await _mergeUserRepository.GetRawUserDetailAsync(userId);
            if (user == null) return null;

            // Format ProfilePicture URL
            string profilePictureUrl = "";
            if (!string.IsNullOrEmpty(user.ProfilePicture))
            {
                profilePictureUrl = $"{AzureBlobConfig.AzurePrefixEndPoint}/{AzureBlobConfig.AzureContainerName}/{user.ProfilePicture}";
            }

            // Check VMS status
            string vmsstatus = await _mergeUserRepository.CheckVmsStatusAsync(user.ResidentContactKey);

            return new UserMergeDetailsDto
            {
                Id = user.id,
                ProfilePicture = profilePictureUrl,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address1,
                Address2 = user.Address2,
                City = user.City,
                State = user.State,
                Zip = user.ZipCode,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                ResidentType = user.FormattedTypes,
                Status = user.Status,
                MasterPassNumber = user.MasterPassNumber,
                ResidentKey = user.ResidentKey,
                ResidentContactKey = user.ResidentContactKey,
                CompanyCode = user.AdminOrganization,
                VmsStatus = vmsstatus,
                RosterNotes = user.RosterNote,
                EmergencyContact = user.EmergancyContactName,
                EmergencyPhone = user.EmergancyContactPhone,
                CheckinNotes = user.CheckInNote,
                UserLead = user.UserLead
            };
        }

        public async Task<bool> ExecuteMergeAsync(ExecuteMergeRequestDto request)
        {
            if (request == null || request.MergedData == null)
            {
                throw new ArgumentException("Invalid merge request payload.");
            }

            if (string.IsNullOrEmpty(request.UserOneId) || string.IsNullOrEmpty(request.UserTwoId))
            {
                throw new ArgumentException("Source User IDs are required.");
            }

            if (request.UserOneId == request.UserTwoId)
            {
                throw new ArgumentException("Cannot merge a user with themselves.");
            }

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var userOne = await _userService.GetById(request.UserOneId);
                if (userOne == null)
                {
                    throw new KeyNotFoundException($"Source User One ({request.UserOneId}) not found.");
                }

                var userTwo = await _userService.GetById(request.UserTwoId);
                if (userTwo == null)
                {
                    throw new KeyNotFoundException($"Source User Two ({request.UserTwoId}) not found.");
                }

                var merged = request.MergedData;

                // 1. Password Hashing: baseline password is (firstName + lastName) lowercase, trimmed, with no spaces
                string rawPassword = EncryptionHelper.GeneratePassword(merged.FirstName, merged.LastName);
                string salt = EncryptionHelper.GenerateSalt();
                string encryptedPassword = EncryptionHelper.HashPassword(rawPassword, salt);

                // 2. Resolve mediaId from tblMediaLibrary
                int resolvedMediaId = 0;
                var profilePicturePath = merged.ProfilePicture;
                if (!string.IsNullOrEmpty(profilePicturePath))
                {
                    var azureBaseUrl = $"{AzureBlobConfig.AzurePrefixEndPoint}/{AzureBlobConfig.AzureContainerName}/";
                    profilePicturePath = profilePicturePath.Replace(azureBaseUrl, "");
                    var mediaIdResult = await _azureBlobService.GetMediaIdByFilePathAsync(profilePicturePath);
                    resolvedMediaId = mediaIdResult ?? 0;
                }

                // 3. Resolve UserLead Guid prefix
                string userLeadId = null;
                if (!string.IsNullOrEmpty(merged.UserLead))
                {
                    userLeadId = merged.UserLead.Split(" - ")[0];
                }

                // 4. Create User entity and insert it
                var user = new User
                {
                    FirstName = merged.FirstName,
                    LastName = merged.LastName,
                    Email = merged.Email,
                    Address1 = merged.Address,
                    Address2 = merged.Address2,
                    City = merged.City,
                    State = merged.State,
                    ZipCode = merged.Zip,
                    PhoneNumber = merged.PhoneNumber,
                    MasterPassNumber = merged.MasterPassNumber,
                    Gender = merged.Gender,
                    BirthDate = merged.BirthDate,
                    ProfilePicture = profilePicturePath,
                    ResidentKey = merged.ResidentKey,
                    ResidentContactKey = merged.ResidentContactKey,
                    AdminOrganization = merged.CompanyCode,
                    CheckInNote = merged.CheckinNotes,
                    RosterNote = merged.RosterNotes,
                    UserLead = userLeadId,
                    EmergancyContactName = merged.EmergencyContact,
                    EmergancyContactPhone = merged.EmergencyPhone,
                    ProfilePictureUplodId = resolvedMediaId
                };

                var newUserId = await _userService.InsertMergedUserAsync(user, encryptedPassword, salt, request.AdminUser);

                // 5. Bind New User to Organization
                await _userService.AddUserOrganizationAsync(newUserId, request.OrgId);

                // 6. Bind New User to Resident Type
                if (!string.IsNullOrEmpty(merged.ResidentType))
                {
                    var residentTypeId = merged.ResidentType.Split(" - ")[0];
                    await _residentTypesService.AddUserResidentTypeAsync(newUserId, residentTypeId);
                }

                // 7. Bind Standard User Permission (Role)
                var permissionId = await _userService.GetPermissionIdByNameAsync("user");
                await _userService.AddUserPermissionAsync(newUserId, permissionId);

                // 8. Deactivate Source Profiles (Status = 'Deleted', Key + ' MERGED')
                await _userService.DeactivateSourceUsersAsync(new[] { request.UserOneId, request.UserTwoId }, request.AdminUser);

                // 9. Remap Historical Records
                // 9a. Orders
                await _orderService.UpdateUserLeadIdAsync(newUserId, new[] { request.UserOneId, request.UserTwoId });

                // 9b. Order Details (Remap userId and userLead columns)
                await _orderDetailsService.UpdateUserMappingAsync(newUserId, new[] { request.UserOneId, request.UserTwoId });

                // 9c. Receipts
                await _orderService.UpdateOrderReceiptUserLeadIdAsync(newUserId, new[] { request.UserOneId, request.UserTwoId });

                // 9d. Account Credits
                var finalUserLead = !string.IsNullOrEmpty(userLeadId) ? userLeadId : newUserId;
                await _accountCreditsService.UpdateUserLeadAsync(finalUserLead, new[] { request.UserOneId, request.UserTwoId });

                // 10. Resolve Admin Full Name & Append Audit Note
                string adminFullName = "Unknown Admin";
                if (!string.IsNullOrEmpty(request.AdminUser))
                {
                    var adminUser = await _userService.GetById(request.AdminUser);
                    if (adminUser != null)
                    {
                        adminFullName = $"{adminUser.FirstName} {adminUser.LastName}";
                    }
                }

                var noteText = $"Created Merged Users by {adminFullName} ({request.AdminUser}) on {DateTime.UtcNow:yyyy-MM-dd hh:mm tt} with User One: {request.UserOneFullName} ({request.UserOneId}) and User Two: {request.UserTwoFullName} ({request.UserTwoId})";

                await _userService.CreateNotes(new NotesModel
                {
                    UserId = newUserId,
                    Note = noteText,
                    CreatedBy = request.AdminUser,
                    NoteType = "Profile"
                });

                scope.Complete();
                return true;
            }
        }
    }
}
