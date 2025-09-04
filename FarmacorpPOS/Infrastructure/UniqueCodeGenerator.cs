using System.Security.Cryptography;
using System.Text;
using Infrastructure.Interfaces;
using Infrastructure.Data;



namespace Infrastructure;

public class UniqueCodeGenerator : IUniqueCodeGenerator
{
    public string NewProductCode() => NewCompactCode();
    public string NewBarcode() => NewNumeric(12); //cantidad de digitos deseados

    private static string NewCompactCode()
    {
        var bytes = RandomNumberGenerator.GetBytes(12);
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var sb = new StringBuilder(20);
        int bits = 0, value = 0;
        foreach (var b in bytes)
        {
            value = (value << 8) | b;
            bits += 8;
            while (bits >= 5)
            {
                sb.Append(alphabet[(value >> (bits - 5)) & 31]);
                bits -= 5;
            }
        }
        if (bits > 0) sb.Append(alphabet[(value << (5 - bits)) & 31]);
        return sb.ToString();
    }

    private static string NewNumeric(int len)
    {
        var bytes = RandomNumberGenerator.GetBytes(len);
        var chars = bytes.Select(b => (char)('0' + (b % 10))).ToArray();
        return new string(chars);
    }
}

