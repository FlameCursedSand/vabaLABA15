using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheLab15._1
{
    internal class Program
    {
        public interface MaleWear
        {
            void WearMan();
        }
        public interface FemaleWear
        {
            void WearWoman();
        }
        public abstract class Wear
        {
            public int Size { get; set; }
            public string Color { get; set; }
            public double Cost { get; set; }

            public Wear(int size, string color, double cost)
            {
                Size = size;
                Color = color;
                Cost = cost;
            }
        }
        public class Tshort : Wear, MaleWear, FemaleWear
        {
            public Tshort(int size, string color, double cost) : base(size, color, cost) { }
            public void WearWoman()
            {
                Console.WriteLine($"Она надела футболку: размер {Size}, цвет {Color}, цена {Cost}");
            }
            public void WearMan()
            {
                Console.WriteLine($"Он надел футболку: размер {Size}, цвет {Color}, цена {Cost}");
            }
        }
        public class Pants : Wear, MaleWear, FemaleWear
        {
            public Pants(int size, string color, double cost) : base(size, color, cost) { }
            public void WearWoman()
            {
                Console.WriteLine($"Она надела штаны: размер {Size}, цвет {Color}, цена {Cost}");
            }
            public void WearMan()
            {
                Console.WriteLine($"Он надел штаны: размер {Size}, цвет {Color}, цена {Cost}");
            }
        }
        public class Skirt : Wear, FemaleWear
        {
            public Skirt(int size, string color, double cost) : base(size, color, cost) { }
            public void WearWoman()
            {
                Console.WriteLine($"Она надела юбку: размер {Size}, цвет {Color}, цена {Cost}");
            }
        }
        public class Tie : Wear, MaleWear
        {
            public Tie(int size, string color, double cost) : base(size, color, cost) { }
            public void WearMan()
            {
                Console.WriteLine($"Он надел галстук: размер {Size}, цвет {Color}, цена {Cost}");
            }
        }
        public class Atelie
        {
            public void ManCloth(Wear[] clothes)
            {
                foreach (var item in clothes)
                {
                    if (item is MaleWear maleClothes)
                    {
                        maleClothes.WearMan();
                        Console.WriteLine();
                    }
                }
            }
            public void WomanCloth(Wear[] clothes)
            {
                foreach (var item in clothes)
                {
                    if (item is FemaleWear womanClothes)
                    {
                        womanClothes.WearWoman();
                        Console.WriteLine();
                    }
                }
            }
            static void Main(string[] args)
            {
                Wear[] arr = new Wear[]
                {
                new Tie(48, "Красный", 1500),
                new Pants(75, "Желтый", 3000),
                new Skirt(74, "Фиолетовый", 3500),
                new Tshort(120, "Синий", 4000)
                };

                Atelie atelie = new Atelie();
                Console.WriteLine("Мужская одежда:");
                atelie.ManCloth(arr);

                Console.WriteLine("Женская одежда:");
                atelie.WomanCloth(arr);
            }
        }
    }
}
