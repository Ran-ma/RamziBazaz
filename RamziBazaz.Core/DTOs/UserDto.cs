namespace RamziBazaz.Core.DTOs
{
    using RamziBazaz.Core.Enums;

    public class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;   // plain password (we will hash it)
        public string FullName { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string? Phone { get; set; }
        public Language Language { get; set; }
    }

}
