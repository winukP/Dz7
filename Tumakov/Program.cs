using Classes;
using Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Tumakov
{
    internal class Program
    {
        public static string Razvorot(string str)
        {
            string newstr = string.Empty;
            for(var i=str.Length-1; i>=0; i--)
            {
                newstr += str[i];
            }
            return newstr;
        }
        public static bool IFormattableIs(object obj)
        {
            return (obj is IFormattable);
        }
        public static bool IFormattableAs(object obj)
        {
            IFormattable newobj = obj as IFormattable;
            if (newobj != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string Gmail(ref string text)
        {
            int index = text.LastIndexOf('#');
            text = text.Substring(index + 2);
            return text;
        }
        static void Main(string[] args)
        {
            //1 задача
            //1 счет
            ShetBank shet = new ShetBank(100, Bank.Tekushet);
            shet.Vlojenie(100);
            shet.Zabiranie(0);
            shet.print();
            Console.WriteLine();
            //2 счет
            ShetBank shet1 = new ShetBank(1000, Bank.Sberegshet);
            shet1.Vlojenie(100);
            shet1.Zabiranie(0);
            shet1.print();
            Console.WriteLine();
            //перевод
            Console.WriteLine("Перевод");
            shet.Perevod(shet1, 30);
            Console.WriteLine();
            //1 счет
            shet.print();
            Console.WriteLine();
            //2 счет
            shet1.print();
            //2 задача
            Console.WriteLine();
            var str=Console.ReadLine();
            Console.WriteLine(Razvorot(str));
            //3 задача
            Console.Write($"Введите имя файла: ");
            var file = Console.ReadLine();
            string data = Path.Combine("..", "..", "Files", file);
            if (File.Exists(data))
            {
                string text=File.ReadAllText(data);
                Console.WriteLine(text);
                string data1= Path.Combine("..", "..", "Files", "NewFile.txt");
                File.WriteAllText(data1, text.ToUpper());
                string newtext=File.ReadAllText(data1);
                Console.WriteLine(newtext);
            }
            else
            {
                Console.WriteLine("Такого файла нет");
            }
            //4 задача
            var obj = 42;
            Console.WriteLine(IFormattableIs(obj));
            Console.WriteLine(IFormattableAs(obj));
            //5 задача
            string Base="..\\..\\Files\\Base.txt";
            string basa = File.ReadAllText(Base);
            Console.WriteLine(basa);
            string gmail = "..\\..\\Files\\Gmail.txt";
            string[] countemail= basa.Split('\n');
            string allemail =string.Empty;
            for(int i=0; i<countemail.Length; i++)
            {
                allemail += Gmail(ref countemail[i]) + '\n';
            }
            File.WriteAllText(gmail, allemail);
            string newBase = File.ReadAllText(gmail);
            Console.WriteLine(newBase);
            //6 задача
            List<Song> music = new List<Song>
            {
                new Song {Name="I really want to stay at your house", Author="Rosa Walton"},
                new Song {Name="Live on Forever", Author="The Afters"},
                new Song {Name="Матушка Земля", Author="Татьяна Куртукова"},
                new Song {Name="Я русский", Author="Шаман"}
            };
            foreach (Song song in music)
            {
                Console.WriteLine(song.Title(song.Name, song.Author));
            }
            bool result = music[0].Equals(music[1]);
            Console.WriteLine($"Сравнение 1 и 2 песни:{result}");
            Console.ReadKey();
        }
    }
}
