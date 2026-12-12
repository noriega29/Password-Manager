namespace Password_Manager.Data.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;

        public int PasswordKdfIterations { get; set; }
        public byte[] PasswordSalt { get; set; } = [];
        public byte[] PasswordWrappedKey { get; set; } = [];

        public int RecoveryKdfIterations { get; set; }
        public byte[] RecoverySalt { get; set; } = [];
        public byte[] RecoveryWrappedKey { get; set; } = [];

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
