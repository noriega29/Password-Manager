using System;
using System.Collections.Generic;
using System.Text;

namespace Password_Manager.Services
{
    public enum StrengthLevel
    {
        VeryWeak,
        Weak,
        Secure,
        VerySecure
    }

    public static class PasswordStrength
    {
        public static double CalculateBits(int length, int poolSize)
        {
            if (length <= 0 || poolSize <= 0) return 0;

            return length * Math.Log2(poolSize);
        }

        public static StrengthLevel GetLevel(double bits)
        {
            if (bits < 40) return StrengthLevel.VeryWeak;
            if (bits < 60) return StrengthLevel.Weak;
            if (bits < 80) return StrengthLevel.Secure;

            return StrengthLevel.VerySecure;
        }
    }
}
