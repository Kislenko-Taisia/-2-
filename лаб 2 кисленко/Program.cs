using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаб_2_кисленко
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
            Publication p1 = new Publication("Николаев Егор Сергеевич", "Системы поддержки принятия решений");
            Article a1 = new Article("Смотряевая Наталья Владимировна", "Данные о продуктах облачной безопасности", "База данных и аналитика", 2021);
            Article a2 = new Article("Александорв Николай Алексеевич ", "Исследование информационных систем", "Исследования в области информационных систем и информационных технологий", 2018);
            Article a3 = new Article("Михайлов Артем Олегович", "Журнал Ассоциации информационных систем", "Статья о компьютерных науках", 2000);
            Textbook t1 = new Textbook("Александорв Николай Алексеевич ", "Исследование информационных систем", 11);
            Textbook t2 = new Textbook("Шпынева Светлана Александровна", "ИСиТ", 10);

            // собираем в список
            List<Publication> все = new List<Publication>();
            все.Add(p1);
            все.Add(a1);
            все.Add(a2);
            все.Add(a3);
            все.Add(t1);
            все.Add(t2);

            // вызываем методы в цикле
            for (int i = 0; i < все.Count; i++)
            {
                все[i].Show();
            }

            Console.ReadLine();
        }
    }
        // 1. Базовый класс
        public class Publication
        {
            // Свойства (поля) базового класса
            public string Аuthor;
            public string Text;

            // Конструктор
            public Publication(string автор, string текст)
            {
                Аuthor = автор;
                Text = текст;
            }

            // Метод базового класса
            public virtual void Show()
            {
                Console.WriteLine($"Публикация: автор = {Аuthor}, текст = {Text}");
            }
        }

        // 2. Производный класс Статья
        public class Article : Publication
        {
            // Новые свойства для Статьи
            public string magazine;
            public int releaseYear;

            // Конструктор
            public Article(string автор, string текст, string журнал, int год)
                : base(автор, текст) // Вызываем конструктор родителя
            {
                magazine = журнал;
                releaseYear = год;
            }

            // Переопределяем метод родителя
            public override void Show()
            {
                Console.WriteLine($"Статья: автор = {Аuthor}, журнал = {magazine}, текст = {Text}, год = {releaseYear}");
            }
        }

        // 3. Производный класс Учебник
        public class Textbook : Publication
        {
            // Новые свойства для Учебника
            public int class1;

            // Конструктор
            public Textbook(string автор, string текст, int класс)
                : base(автор, текст) // Вызываем конструктор родителя
            {
                class1 = класс;
            }

            // Переопределяем метод родителя
            public override void Show()
            {
                Console.WriteLine($"Учебник: автор = {Аuthor}, класс = {class1}, текст = {Text}");
            }
        }

    }

