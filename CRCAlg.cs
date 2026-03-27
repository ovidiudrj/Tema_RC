using System;

namespace TEMA1_RC
{
    public static class CrcAlgorithm
    {
        public const string GeneratorPolynomial = "1011";

        public static string CalculateFCS(string data, bool logSteps = false)
        {
            string paddedData = data + new string('0', GeneratorPolynomial.Length - 1);
            char[] dividend = paddedData.ToCharArray();
            char[] poly = GeneratorPolynomial.ToCharArray();

            if (logSteps) Console.WriteLine($"\n[CRC] Calcul Sursa | Date: {data} | Polinom: {GeneratorPolynomial}");

            for (int i = 0; i <= dividend.Length - poly.Length; i++)
            {
                if (dividend[i] == '1')
                {
                    if (logSteps) Console.WriteLine($"[CRC] XOR index {i}: {new string(dividend)}");
                    for (int j = 0; j < poly.Length; j++)
                    {
                        dividend[i + j] = dividend[i + j] == poly[j] ? '0' : '1';
                    }
                }
            }

            string fcs = new string(dividend).Substring(dividend.Length - (poly.Length - 1));
            if (logSteps) Console.WriteLine($"[CRC] FCS Sursa: {fcs}\n");
            return fcs;
        }

        public static bool VerifyData(string payload, string receivedFcs, bool logSteps = false)
        {
            string messageToVerify = payload + receivedFcs;
            char[] dividend = messageToVerify.ToCharArray();
            char[] poly = GeneratorPolynomial.ToCharArray();

            if (logSteps) Console.WriteLine($"\n[CRC] Verificare Destinatie | Mesaj: {messageToVerify} | Polinom: {GeneratorPolynomial}");

            for (int i = 0; i <= dividend.Length - poly.Length; i++)
            {
                if (dividend[i] == '1')
                {
                    if (logSteps) Console.WriteLine($"[CRC] XOR index {i}: {new string(dividend)}");
                    for (int j = 0; j < poly.Length; j++)
                    {
                        dividend[i + j] = dividend[i + j] == poly[j] ? '0' : '1';
                    }
                }
            }

            string remainder = new string(dividend).Substring(dividend.Length - (poly.Length - 1));
            if (logSteps) Console.WriteLine($"[CRC] Rest Destinatie: {remainder}\n");

            return !remainder.Contains("1");
        }
    }
}