namespace IdentityService.Models
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<UserRole> Users { get; set; } = new List<UserRole>();
    }
}
