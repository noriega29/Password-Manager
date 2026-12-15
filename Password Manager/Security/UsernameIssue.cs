namespace Password_Manager.Security
{
    public enum UsernameIssue
    {
        None,
        TooShort,
        TooLong,
        InvalidCharacters,
        Taken   // Lo marca AuthService al consultar la base de datos; UsernamePolicy nunca lo devuelve.
    }
}
