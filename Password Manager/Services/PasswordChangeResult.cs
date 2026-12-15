using Password_Manager.Security;

namespace Password_Manager.Services
{
    public sealed record PasswordChangeResult(bool CurrentPasswordIsCorrect, PasswordIssue NewPasswordIssue)
    {
        public bool Succeeded => CurrentPasswordIsCorrect && NewPasswordIssue == PasswordIssue.None;
    }
}
