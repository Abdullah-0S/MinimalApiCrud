namespace UserAuth.DTOs
{
        public record RequestUser
        (
            string Username,
            string Password
        );
        public record ResponseUser
        (    
            string Username,
            DateTime CreatedAt
        );
    
        public record UpdateUser
        (
            string? Username,
            string? Password
        );
}
