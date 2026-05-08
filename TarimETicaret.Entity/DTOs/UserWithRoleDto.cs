namespace TarimETicaret.Entity.DTOs
{
    public class UserWithRoleDto
    {
            public string Id { get; set; } = null!;
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string Role { get; set; } = null!;
            public DateTime CreatedAt { get; set; }
    }
}
