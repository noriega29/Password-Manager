using Password_Manager.Security;

namespace Password_Manager.Services
{
    public sealed class RegistrationResult
    {
        private RegistrationResult(UsernameIssue usernameIssue, PasswordIssue passwordIssue, PendingRegistration? pending)
        {
            UsernameIssue = usernameIssue;
            PasswordIssue = passwordIssue;
            Pending = pending;
        }

        public UsernameIssue UsernameIssue { get; }

        public PasswordIssue PasswordIssue { get; }

        // Solo tiene valor cuando todo salió bien.
        public PendingRegistration? Pending { get; }

        public bool Succeeded => Pending is not null;

        internal static RegistrationResult Failed(UsernameIssue usernameIssue, PasswordIssue passwordIssue)
        {
            return new RegistrationResult(usernameIssue, passwordIssue, null);
        }

        internal static RegistrationResult Success(PendingRegistration pending)
        {
            return new RegistrationResult(UsernameIssue.None, PasswordIssue.None, pending);
        }
    }
}
