namespace TaskFlow.Domain.Entity
{
    public class Organiztion
    {
        public Guid Id { get; set; }
        public string OrganiztionName { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty; // Domain of the organization
        public bool IsActive { get; set; } = true; // Status of the organization    
    }
}
