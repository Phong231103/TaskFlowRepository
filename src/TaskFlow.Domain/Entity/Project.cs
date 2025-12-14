namespace TaskFlow.Domain.Entity
{
    public class Project
    {
        public Guid Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid OrganizationId { get; set; }
        public bool IsActive { get; set; } = true; // Status of the project
    }
}
