using System.Runtime.Loader;
using System.Text;
using System.Text.RegularExpressions;

namespace Szyfrowanie
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Podaj tekst");
            string text = Console.ReadLine()!;
            Console.WriteLine("Podaj klucz");
            string key = Console.ReadLine()!;
            string encrypted = Crypt(text, key);
            Console.WriteLine($"Zaszyfrowane: {encrypted}");
            string decrypted = Crypt(encrypted, key, true);
            Console.WriteLine($"Odszyfrowane: {decrypted}");

        }

        public static string Crypt(string text, string key, bool decrypt = false)
        {
            if(!Regex.IsMatch(key, @"^[a-zA-Z]+$"))
            {
                Console.WriteLine("Niepoprawny klucz: tylko litery zezwolone");
                return text;
            }

            StringBuilder result = new StringBuilder(text.Length);
            
            int i = 0;
            key = key.ToUpper();

            foreach(char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    int move = key[i %  key.Length] - 'A';
                    if (decrypt)
                        move = 26 - move;
                    char newChar = (char)((c - baseChar + move) % 26 + baseChar);
                    result.Append(newChar);
                    i++;
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }
    }
}