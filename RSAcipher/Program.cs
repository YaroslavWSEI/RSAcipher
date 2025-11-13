using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        // Utworzenie obiektu RSA
        using (RSA rsa = RSA.Create())
        {
            rsa.KeySize = 2048; // długość klucza

            // Tekst do zaszyfrowania
            string tekstJawny = "Tajna wiadomość RSA";
            Console.WriteLine("Tekst jawny: " + tekstJawny);

            // Zamiana tekstu na bajty
            byte[] dane = Encoding.UTF8.GetBytes(tekstJawny);

            // Szyfrowanie kluczem publicznym
            byte[] zaszyfrowane = rsa.Encrypt(dane, RSAEncryptionPadding.OaepSHA256);
            string tekstZaszyfrowany = Convert.ToBase64String(zaszyfrowane);
            Console.WriteLine("\nZaszyfrowane (Base64): " + tekstZaszyfrowany);

            // Odszyfrowanie kluczem prywatnym
            byte[] odszyfrowane = rsa.Decrypt(zaszyfrowane, RSAEncryptionPadding.OaepSHA256);
            string tekstOdszyfrowany = Encoding.UTF8.GetString(odszyfrowane);
            Console.WriteLine("\nOdszyfrowane: " + tekstOdszyfrowany);
        }

        Console.ReadLine();
    }
}