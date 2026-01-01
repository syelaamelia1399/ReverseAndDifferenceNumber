using System;
using System.Text;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Masukkan angka: ");
            string input = ReadOnlyNumber();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("\nInput tidak valid.");
            }
            else
            {
                int angka = int.Parse(input);

                char[] reversed = input.ToCharArray();
                Array.Reverse(reversed);
                int angkaReverse = int.Parse(new string(reversed));

                int selisih = Math.Abs(angka - angkaReverse);

                Console.WriteLine($"\nAngka   : {angka}");
                Console.WriteLine($"Reverse : {angkaReverse}");
                Console.WriteLine($"Selisih : {selisih}");
            }

            string jawab;
            do
            {
                Console.Write("\nMau input lagi? (Y/N): ");
                jawab = Console.ReadLine().Trim();

                if (!jawab.Equals("Y", StringComparison.OrdinalIgnoreCase) &&
                    !jawab.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Input harus Y atau N!");
                }

            } while (!jawab.Equals("Y", StringComparison.OrdinalIgnoreCase) &&
                     !jawab.Equals("N", StringComparison.OrdinalIgnoreCase));

            if (jawab.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nProgram selesai.");
                Thread.Sleep(1000); // delay 1 detik
                return; // TUTUP APLIKASI
            }

            Console.WriteLine();
        }
    }

    static string ReadOnlyNumber()
    {
        StringBuilder sb = new StringBuilder();
        ConsoleKeyInfo key;

        while (true)
        {
            key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
            {
                sb.Remove(sb.Length - 1, 1);
                Console.Write("\b \b");
                continue;
            }

            if (char.IsDigit(key.KeyChar))
            {
                sb.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        return sb.ToString();
    }
}
