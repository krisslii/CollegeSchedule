namespace CollegeSchedule.DTO
{
    public class GroupDto
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = null!;
        public int Course { get; set; }
        public int SpecialtyId { get; set; }
        public string? SpecialtyName { get; set; }
    }
}