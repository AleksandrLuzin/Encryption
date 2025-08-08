using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите строку на английском для шифрования:");
        string input = Console.ReadLine();

        Console.WriteLine("Введите значение сдвига:");
        int shift = int.Parse(Console.ReadLine());

        string encryptedText = Encrypt(input, shift);
        Console.WriteLine("Зашифрованный текст: " + encryptedText);

        string decryptedText = Decrypt(encryptedText, shift);
        Console.WriteLine("Расшифрованный текст: " + decryptedText);
    }

    static string Encrypt(string input, int shift)
    {
        string encryptedText = "";

        foreach (char c in input)
        {
            if (Char.IsLetter(c))
            {
                char encryptedChar = (char)(((int)c + shift - 97) % 26 + 97);
                encryptedText += encryptedChar;
            }
            else
            {
                encryptedText += c;
            }
        }

        return encryptedText;
    }

    static string Decrypt(string input, int shift)
    {
        string decryptedText = "";

        foreach (char c in input)
        {
            if (Char.IsLetter(c))
            {
                char decryptedChar = (char)(((int)c - shift - 97 + 26) % 26 + 97);
                decryptedText += decryptedChar;
            }
            else
            {
                decryptedText += c;
            }
        }

        return decryptedText;
    }
}