namespace Password_Manager.Security
{
    // Los seis valores que cierran la clave de datos de una cuenta.
    // Son exactamente lo que se guarda en la tabla Users.
    // Ninguno es secreto por sí solo: sin la contraseña o el código no sirven.
    public sealed record AccountKeyData(
        int PasswordKdfIterations,
        byte[] PasswordSalt,
        byte[] PasswordWrappedKey,
        int RecoveryKdfIterations,
        byte[] RecoverySalt,
        byte[] RecoveryWrappedKey);
}
