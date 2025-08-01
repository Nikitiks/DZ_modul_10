using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_modul_10
{
    using System;
    using System.Diagnostics;

    public class Play : IDisposable
    {

        private string title;
        private string authorFullName;
        private string genre;
        private int year;

        private bool dispos = false;
        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название пьесы не может быть пустым");
                title = value;
            }
        }

        public string AuthorFullName
        {
            get => authorFullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ФИО автора не может быть пустым");
                authorFullName = value;
            }
        }

        public string Genre
        {
            get => genre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Жанр не может быть пустым");
                genre = value;
            }
        }

        public int Year
        {
            get => year;
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1500 || value > currentYear)
                    throw new ArgumentException($"Год выпуска должен быть в диапазоне 1500 — {currentYear}");
                year = value;
            }
        }


        public Play(string title, string authorFullName, string genre, int year)
        {
            Console.WriteLine("Создание объекта");
            Title = title;
            AuthorFullName = authorFullName;
            Genre = genre;
            Year = year;
        }

        ~Play()
        {
            Dispose(false);
            Console.WriteLine("Удаление объекта деструктором");

        }
        public override string ToString()
        {
            return $"Пьеса: \"{Title}\"\nАвтор: {AuthorFullName}\nЖанр: {Genre}\nГод выпуска: {Year}";
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disp)
        {
            if (dispos) return;

            if(disp)
            {
                Console.WriteLine("Очистка мусора");
                GC.Collect();
            }

            dispos = true;
        }
    }
    public enum ShopType
    {
        Продовольственный,
        Хозяйственный,
        Одежда,
        Обувь
    }

    public class Shop : IDisposable
    {
        private string name;
        private string address;
        private ShopType type;

        private bool dispos = false;
        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название магазина не может быть пустым.");
                name = value;
            }
        }

        public string Address
        {
            get => address;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Адрес магазина не может быть пустым.");
                address = value;
            }
        }

        public ShopType Type
        {
            get => type;
            set => type = value;
        }

        public Shop(string name, string address, ShopType type)
        {
            Console.WriteLine("Создание магазина...");
            Name = name;
            Address = address;
            Type = type;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Информация о магазине:");
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Адрес: {Address}");
            Console.WriteLine($"Тип: {Type}");
        }

        public override string ToString()
        {
            return $"Магазин \"{Name}\" по адресу \"{Address}\" (Тип: {Type})";
        }


        public void Dispose()
        {
            Dispose(true); 
            GC.SuppressFinalize(this); 
        }

        protected virtual void Dispose(bool disp)
        {
            if (dispos) return;


            if (disp)
            { 
                Console.WriteLine("Очистка мусора");
                GC.Collect(); 
            }

            dispos = true;
        }

        ~Shop()
        {
          Dispose(false); 
            
          Console.WriteLine($"Удаление магазина \"{Name}\" деструктором.");
        }
    }

    public class MemoryAllocator : IDisposable
    {
        private const int l = 1000000;
        private object[] objects = new object[l];

        Stopwatch stopwatch = new Stopwatch();

        private bool dispos = false;
        public MemoryAllocator()
        {
            stopwatch.Start();
            Random r = new Random();
            for(int i =0; i < l; i++)
            {
                objects[i] = r.Next(1,100);
            }
            stopwatch.Stop();
            Console.WriteLine("Массив создан за " + stopwatch.ElapsedMilliseconds + " мс");
        }
        public void SimulateMemoryPressure()
        {
            Console.WriteLine("Симуляция давления на память...");
            for (int i = 0; i < 10000; i++)
            {
                byte[] temp = new byte[1024 * 100]; 
            }
        }
        public void ShowGenerations()
        {
            if (objects == null)
            {
                Console.WriteLine("Объекты уже удалены.");
                return;
            }

            Console.WriteLine($"Поколение массива:{GC.GetGeneration(this)}");
            Console.WriteLine($"Поколение первого элемента: {GC.GetGeneration(objects[0])}");
        }
        public void ForceGCAndCheckGenerations()
        {
            Console.WriteLine("Принудительный вызов сборщика мусора...");
            GC.Collect();              
            GC.WaitForPendingFinalizers();
            GC.Collect();

            ShowGenerations();          
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disp)
        {
            if (dispos) return;

            if (disp)
            {
                GC.Collect();
                
            }

            dispos = true;
        }
        ~MemoryAllocator()
        {
            Dispose(false);
        }
    }
}
