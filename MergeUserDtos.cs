using System;
using System.Text.Json.Serialization;

namespace etrakbe.Model.Entities
{
    public class UserMergeCandidateDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class UserMergeDetailsDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("profilePicture")]
        public string ProfilePicture { get; set; }

        [JsonPropertyName("First Name")]
        public string? FirstName { get; set; }

        [JsonPropertyName("Last Name")]
        public string? LastName { get; set; }

        [JsonPropertyName("Email")]
        public string? Email { get; set; }

        [JsonPropertyName("Phone Number")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("Address")]
        public string? Address { get; set; }

        [JsonPropertyName("Address 2")]
        public string? Address2 { get; set; }

        [JsonPropertyName("City")]
        public string? City { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("zip")]
        public string? Zip { get; set; }

        [JsonPropertyName("Birth Date")]
        public DateTime? BirthDate { get; set; }

        [JsonPropertyName("Gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("Resident Type")]
        public string? ResidentType { get; set; }

        [JsonPropertyName("Status")]
        public string? Status { get; set; }

        [JsonPropertyName("masterPassNumber")]
        public string? MasterPassNumber { get; set; }

        [JsonPropertyName("residentKey")]
        public string? ResidentKey { get; set; }

        [JsonPropertyName("residentContactKey")]
        public string? ResidentContactKey { get; set; }

        [JsonPropertyName("companyCode")]
        public string? CompanyCode { get; set; }

        [JsonPropertyName("vmsstatus")]
        public string? VmsStatus { get; set; }

        [JsonPropertyName("Roster Notes")]
        public string? RosterNotes { get; set; }

        [JsonPropertyName("Emergency Contact")]
        public string? EmergencyContact { get; set; }

        [JsonPropertyName("Emergency Phone")]
        public string? EmergencyPhone { get; set; }

        [JsonPropertyName("Checkin Notes")]
        public string? CheckinNotes { get; set; }

        [JsonPropertyName("User Lead")]
        public string? UserLead { get; set; }
    }

    public class MergedUserFieldsDto
    {
        [JsonPropertyName("First Name")]
        public string? FirstName { get; set; }

        [JsonPropertyName("Last Name")]
        public string? LastName { get; set; }

        [JsonPropertyName("Email")]
        public string? Email { get; set; }

        [JsonPropertyName("Address")]
        public string? Address { get; set; }

        [JsonPropertyName("Address 2")]
        public string? Address2 { get; set; }

        [JsonPropertyName("City")]
        public string? City { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("zip")]
        public string? Zip { get; set; }

        [JsonPropertyName("Phone Number")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("masterPassNumber")]
        public string? MasterPassNumber { get; set; }

        [JsonPropertyName("Gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("Birth Date")]
        public DateTime? BirthDate { get; set; }

        [JsonPropertyName("profilePicture")]
        public string? ProfilePicture { get; set; }

        [JsonPropertyName("residentKey")]
        public string? ResidentKey { get; set; }

        [JsonPropertyName("residentContactKey")]
        public string? ResidentContactKey { get; set; }

        [JsonPropertyName("companyCode")]
        public string? CompanyCode { get; set; }

        [JsonPropertyName("User Lead")]
        public string? UserLead { get; set; }

        [JsonPropertyName("Checkin Notes")]
        public string? CheckinNotes { get; set; }

        [JsonPropertyName("Roster Notes")]
        public string? RosterNotes { get; set; }

        [JsonPropertyName("Emergency Contact")]
        public string? EmergencyContact { get; set; }

        [JsonPropertyName("Emergency Phone")]
        public string? EmergencyPhone { get; set; }

        [JsonPropertyName("Resident Type")]
        public string? ResidentType { get; set; }
    }

    public class ExecuteMergeRequestDto
    {
        [JsonPropertyName("userOneId")]
        public string? UserOneId { get; set; }

        [JsonPropertyName("userTwoId")]
        public string? UserTwoId { get; set; }

        [JsonPropertyName("orgid")]
        public string? OrgId { get; set; }

        [JsonPropertyName("adminuser")]
        public string? AdminUser { get; set; }

        [JsonPropertyName("userOneFullName")]
        public string? UserOneFullName { get; set; }

        [JsonPropertyName("userTwoFullName")]
        public string? UserTwoFullName { get; set; }

        [JsonPropertyName("mergedData")]
        public MergedUserFieldsDto? MergedData { get; set; }
    }
}
