namespace Password_Manager.Security
{
    // Resultado de crear una cuenta nueva.
    // Keys se guarda en la base de datos; DataKey va a la sesión;
    // RecoveryCode se muestra al usuario una sola vez y no se guarda en ningún lado.
    public sealed record NewAccountKeys(
        AccountKeyData Keys,
        byte[] DataKey,
        string RecoveryCode);
}
