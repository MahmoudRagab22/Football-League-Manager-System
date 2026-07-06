using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Entities.Marker;
using LeagueManager.Domain.Enums;
using LeagueManager.Domain.ValueObjects;
namespace LeagueManager.Domain.Entities
{
    public class Club : AuditableEntity, IAggregateRoot
    {
        private readonly List<StaffMember> _staffMembers = new();

        public string Name { get; private set; } = string.Empty;
        public string? PhotoUrl { get; private set; }
        public int FoundedYear { get; private set; }
        public string? WebsiteUrl { get; private set; }
        public bool IsDeleted { get; private set; } = false;
        public Guid StadiumId { get; private set; }
        public Guid LeagueId { get; private set; }

        public SocialLinks? Links { get; private set; }
        public Address Address { get; private set; } = default!;
        public IReadOnlyCollection<StaffMember> StaffMembers => _staffMembers;



        #region Private Constructors
        private Club()
        {

        }
        private Club(string name, string? photoUrl, string? createdBy, string? websiteUrl, int foundedYear, Guid stadiumId, Address address, Guid leagueId)
        {
            Id = Guid.NewGuid();
            Name = name;
            PhotoUrl = photoUrl;
            WebsiteUrl = websiteUrl;
            CreatedBy = createdBy;
            FoundedYear = foundedYear;
            StadiumId = stadiumId;
            CreatedAt = DateTime.UtcNow;
            Address = address;
            LeagueId = leagueId;
        }
        #endregion

        #region Create Factory Method
        public static Club Create(string name, string? photoUrl, string? createdBy, string? websiteUrl, int foundedYear, Guid stadiumId, Address address, Guid leagueId)
        {

            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Club name is required");

            if (foundedYear < 1857 || foundedYear > DateTime.UtcNow.Year)
                throw new Exception("Invalid founded year");

            if (stadiumId == Guid.Empty)
                throw new Exception("Club must have a stadium");

            if (!string.IsNullOrWhiteSpace(websiteUrl) && !Uri.IsWellFormedUriString(websiteUrl, UriKind.Absolute))
                throw new Exception("Invalid website URL From Club");

            if (!string.IsNullOrWhiteSpace(photoUrl) && !Uri.IsWellFormedUriString(photoUrl, UriKind.Absolute))
                throw new Exception("Invalid photo URL");

            if (address is null)
                throw new Exception("Address is required");

            if(leagueId == Guid.Empty)
                throw new Exception("LeagueId is required");

            return new Club(name, photoUrl, createdBy, websiteUrl, foundedYear, stadiumId, address, leagueId);
        } 
        #endregion

        #region Update
        public void UpdateName(string name, string? updatedBy)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Club name is required");

            Name = name;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void ChangeStadium(Guid stadiumId, string? updatedBy)
        {
            if (stadiumId == Guid.Empty)
                throw new Exception("Club must have a valid stadium");

            if (StadiumId == stadiumId)
                return; // مفيش تغيير

            StadiumId = stadiumId;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateWebsite(string? websiteUrl, string? updatedBy)
        {
            if (!string.IsNullOrWhiteSpace(websiteUrl) && !Uri.IsWellFormedUriString(websiteUrl, UriKind.Absolute))
            {
                throw new Exception("Invalid website URL From Club");
            }

            WebsiteUrl = websiteUrl;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateFoundedYear(int foundedYear, string? updatedBy)
        {
            if (foundedYear < 1857 || foundedYear > DateTime.UtcNow.Year)
                throw new Exception("Invalid founded year");

            FoundedYear = foundedYear;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateAddress(Address address, string? updatedBy)
        {
            if (address is null)
                throw new Exception("Address is required");

            Address = address;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateSocialLinks(SocialLinks socialLinks, string? updatedBy)
        {
            if (socialLinks is null)
                throw new Exception("Social links required");

            Links = socialLinks;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        #endregion

        #region Soft Delete
        public void MarkAsDeleted(string? updatedBy)
        {

            IsDeleted = true;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        } 
        #endregion

        #region Staff Management
        public void AddStaffMember(StaffMember staffMember)
        {
            if (staffMember is null)
                throw new ArgumentNullException(nameof(staffMember));

            if (StaffMembers.Any(s =>
                  s.FullName == staffMember.FullName &&
                  s.Role == staffMember.Role))
                throw new Exception("Staff member already exists");

            if (staffMember.Role == StaffRole.Coach &&
                StaffMembers.Any(s => s.Role == StaffRole.Coach))
            {
                throw new Exception("Only one coach allowed");
            }

            _staffMembers.Add(staffMember);
        }
        public void RemoveStaffMember(StaffMember staffMember)
        {
            if (!StaffMembers.Any(s => s.Id == staffMember.Id))
                throw new Exception("Staff member not found");

            _staffMembers.Remove(staffMember);
        }
        #endregion

    }
}
