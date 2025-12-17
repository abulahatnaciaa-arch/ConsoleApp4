using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
                //1
                //string name = "  анна ";
                //string city = "москва";

                //name = name.Trim();
                //name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
                //city = city.ToUpper();

                //string result = $"Привет, {name} из {city}!";
                //Console.WriteLine(result);




                // 2

                //string text = "C# это современный язык программирования.";

                //            int totalChars = text.Length;
                //            int wordCount = text.Split(' ').Length;
                //            int wordPosition = text.IndexOf("язык");
                //            bool startsWithCSharp = text.StartsWith("C#");

                //            Console.WriteLine($"Общее количество символов: {totalChars}");
                //            Console.WriteLine($"Количество слов: {wordCount}");
                //            Console.WriteLine($"Позиция слова 'язык': {wordPosition}");
                //            Console.WriteLine($"Начинается с 'C#': {startsWithCSharp}");







                //3.
                //string phone = "+79161234567";

                //string countryCode = phone.Substring(0, 2);
                //string operatorCode = phone.Substring(2, 3);
                //string part1 = phone.Substring(5, 3);
                //string part2 = phone.Substring(8, 2);
                //string part3 = phone.Substring(10, 2);

                //string formattedPhone = $"{countryCode} ({operatorCode}) {part1}-{part2}-{part3}";
                //Console.WriteLine(formattedPhone);







                // 4.
                //string email = "user.example@gmail.com";

                //            if (email.Contains('@'))
                //            {
                //                int atIndex = email.IndexOf('@');
                //                string username = email.Substring(0, atIndex);
                //                string domain = email.Substring(atIndex);

                //                string maskedUsername = new string('*', username.Length);
                //                string maskedEmail = maskedUsername + domain;

                //                Console.WriteLine(maskedEmail);
                //            }
                //            else
                //            {
                //                Console.WriteLine("Некорректный email адрес");
                //            }







                // 5.

                //Console.Write("Введите слово для проверки на палиндром: ");
                //string input = Console.ReadLine();
                //bool isPalindrome = IsPalindrome(input);

                //if (isPalindrome)
                //{
                //    Console.WriteLine($"Слово '{input}' является палиндромом.");
                //}
                //else
                //{
                //    Console.WriteLine($"Слово '{input}' не является палиндромом.");
                //}
                // bool IsPalindrome(string word)
                //{
                //    string lowerWord = word.ToLower();
                //    int left = 0;
                //    int right = lowerWord.Length - 1;

                //    while (left < right)
                //    {
                //        if (lowerWord[left] != lowerWord[right])
                //        {
                //            return false;
                //        }

                //        left++;
                //        right--;
                //    }

                //    return true;
                //}






                //6.

                //StringBuilder sb = new StringBuilder();

                //for (int i = 1; i <= 10; i++)
                //{
                //    sb.Append(i);
                //    sb.Append(',');
                //}

                //if (sb.Length > 0)
                //{
                //    sb.Length--; 
                //}

                //sb.Insert(0, "Числа: ");
                //sb.Append('.');

                //Console.WriteLine(sb.ToString());







                // 7.


                //StringBuilder sb = new StringBuilder();

                //for (int i = 1; i <= 5; i++)
                //{
                //    for (int j = 1; j <= 5; j++)
                //    {
                //        sb.AppendLine($"{i} x {j} = {i * j}");
                //    }
                //}

                //Console.WriteLine(sb.ToString());






                //8
                //string fruits = "яблоко, банан , апельсин,киви, груша";

                //string[] fruitsArray = fruits.Split(',', StringSplitOptions.RemoveEmptyEntries);

                //for (int i = 0; i < fruitsArray.Length; i++)
                //{
                //    fruitsArray[i] = fruitsArray[i].Trim();
                //}

                //Array.Sort(fruitsArray);

                //string result = string.Join("; ", fruitsArray);
                //Console.WriteLine(result);




                // 9

                //Console.Write("Введите слово на английском (строчные буквы): ");
                //string word = Console.ReadLine();

                //StringBuilder sb = new StringBuilder();

                //foreach (char c in word)
                //{
                //    if (c >= 'a' && c <= 'z')
                //    {
                //        char shiftedChar = (char)(((c - 'a' + 3) % 26) + 'a');
                //        sb.Append(shiftedChar);
                //    }
                //    else
                //    {
                //        sb.Append(c);
                //    }
                //}

                //Console.WriteLine($"Зашифрованное слово: {sb}");




                //10.
                //using System.Security.Cryptography;

                //Random random = new Random();
                //StringBuilder sb = new StringBuilder();

                //// 3 случайные строчные буквы
                //for (int i = 0; i < 3; i++)
                //{
                //    sb.Append((char)random.Next('a', 'z' + 1));
                //}

                //// 3 случайные цифры
                //for (int i = 0; i < 3; i++)
                //{
                //    sb.Append(random.Next(0, 10));
                //}

                //// 2 случайные заглавные буквы
                //for (int i = 0; i < 2; i++)
                //{
                //    sb.Append((char)random.Next('A', 'Z' + 1));
                //}

                //// Перемешиваем символы
                //string password = new string(sb.ToString().OrderBy(x => random.Next()).ToArray());

                //Console.WriteLine($"Сгенерированный пароль: {password}");
            }
        }
    }


  
