using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //char[] alphabet = { 'а', 'б', 'в', 'г', 'д', 'е', 'ё', 'ж', 'з', 'и', 
            //    'й', 'к', 'л', 'м', 'н', 'о', 'п', 'р', 'с', 'т', 'у', 'ф', 'х', 'ц', 
            //    'ч', 'ш', 'щ', 'ъ', 'ы', 'ь', 'э', 'ю', 'я' , 'А' , 'Б' , 'В' , 'Г'
            //     , 'Д' , 'Е' , 'Ё' , 'Ж' , 'З' , 'И' , 'Й'  , 'К' , 'Л', 'М', 'Н', 
            //    'О', 'П', 'Р', 'С', 'Т', 'У', 'Ф', 'Х', 'Ц',
            //    'Ч', 'Ш', 'Щ', 'Ъ', 'Ы', 'Ь', 'Э', 'Ю', 'Я' };

            //Console.Write("Введите фразу: ");
            //string phrase = Console.ReadLine(); 

            //char[] phraseArr = phrase.ToCharArray();
            //char[] finalArr = phraseArr; 
            //char[] finalArr2 = phraseArr; 

            //for (int k = 0; k < phraseArr.Length; k++)
            //{
            //    int ch = phraseArr[k];
            //    for (int i = 0; i < alphabet.Length; i++) 
            //    {                                           
            //        if (ch == alphabet[i]) 
            //        {                         
            //            int n = i + 3;
            //            if (n > 33)
            //            {
            //                n = n % 33;
            //            }

            //            finalArr[k] = alphabet[n]; 
            //        }
            //        if (ch == ' ') 
            //        {
            //            finalArr[k] = ' ';
            //        }
            //    }
            //}
            //Console.WriteLine("Шифрую:");
            //foreach (char item in finalArr)
            //{
            //    Console.Write(item);
            //}



            //for (var q = 0; q < phraseArr.Length; q++)
            //{
            //    var chr = phraseArr[q]; 
            //    for (int r = 0; r < alphabet.Length; r++) 
            //    {                                          
            //        if (chr == alphabet[r]) 
            //        {                         
            //            int m = r - 3; 
            //            if (m < 0)
            //            {
            //                m = 33 + m;
            //            }

            //            finalArr2[q] = alphabet[m];
            //        }
            //        if (chr == ' ') 
            //        {
            //            finalArr2[q] = ' ';
            //        }
            //    }
            //}

            //Console.WriteLine("\nДешифрую:");
            //foreach (char item in finalArr2)
            //{
            //    Console.Write(item);
            //}


            //int[,] numbersOne = { { 1, 32, 3 }, { 65, 7, 4 }, { 12, 9, 5 } };
            //int[,] numbersTwo = { { 14, 43, 47 }, { 6, 3, 4 }, { 28, 76, 5 } };

            // умножение на

            //Console.WriteLine("на какое число хотите умножить масссивы?");
            //int multi = Convert.ToInt32(Console.ReadLine());
            //for (int i = 0; i < numbersOne.GetLength(0); i++)
            //{
            //    for (int j = 0; j < numbersOne.GetLength(0); j++)
            //    {
            //        Console.Write((numbersOne[i, j] * multi) + "\t");
            //    }
            //    Console.WriteLine();
            //}
            //for (int i = 0; i < numbersTwo.GetLength(0); i++)
            //{
            //    for (int j = 0; j < numbersTwo.GetLength(0); j++)
            //    {
            //        Console.Write((numbersTwo[i, j] * multi) + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //сложение

            //for(int i = 0; i < numbersTwo.GetLength(0); i++)
            //{
            //    for (int j = 0; j < numbersTwo.GetLength(0); j++)
            //    {
            //        Console.Write((numbersOne[i, j] + numbersTwo[i, j]) + "\t");

            //    }
            //    Console.WriteLine();
            //}

            //умножение 

            //for (int i = 0; i < numbersTwo.GetLength(0); i++)
            //{
            //    for (int j = 0; j < numbersTwo.GetLength(0); j++)
            //    {
            //        Console.Write((numbersOne[i, j] * numbersTwo[i, j]) + "\t");

            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("введите 1 число");
            //int numberOne = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("введите 2 число");
            //int numberTwo = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("какую операцию хотите провести? 1 = + , 2 = -");
            //int sign = Convert.ToInt32(Console.ReadLine());
            //if (sign == 1)
            //{
            //    Console.WriteLine(numberTwo + numberOne);
            //}
            //else if (sign == 2)
            //{
            //    Console.WriteLine(numberOne - numberTwo);
            //}
            //else
            //{
            //    Console.WriteLine("Ошибка");
            //}

        }
    }
}
