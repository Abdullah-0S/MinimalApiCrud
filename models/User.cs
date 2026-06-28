namespace UserAuth.models
{
    public class User
    {
        public int Id { get; set; } 
        public string Username { get; set; } = "";

        public string HashedPassword { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpadteAt { get; set; }

    }
}