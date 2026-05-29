using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//-все компьютеры с указанным процессором. Название процессора запросить у пользователя;
//-все компьютеры с объемом ОЗУ не ниже, чем указано. Объем ОЗУ запросить у пользователя;
//-вывести весь список, отсортированный по увеличению стоимости;
//-вывести весь список, сгруппированный по типу процессора;
//-найти самый дорогой и самый бюджетный компьютер;
//-есть ли хотя бы один компьютер в количестве не менее 30 штук?

namespace HW19_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Computer> computers = new List<Computer>()
            {
                new Computer { Code = 11101, Brand = "ASUS ROG Strix", CPUType = "Intel Core i7-13700K", CPUFrequency = 3.4, RamSize = 32, HardDiskSize = 2000, GPUMemorySize = 12, Price = 185000, Quantity = 15 },
                new Computer { Code = 11102, Brand = "HP Pavilion", CPUType = "Intel Core i5-12400", CPUFrequency = 2.5, RamSize = 16, HardDiskSize = 1000, GPUMemorySize = 6, Price = 95000, Quantity = 29 },
                new Computer { Code = 11103, Brand = "Lenovo Legion", CPUType = "AMD Ryzen 7 7800X", CPUFrequency = 4.2, RamSize = 32, HardDiskSize = 2000, GPUMemorySize = 16, Price = 210000, Quantity = 20 },
                new Computer { Code = 11104, Brand = "Acer Nitro 5", CPUType = "Intel Core i5-12400", CPUFrequency = 2.7, RamSize = 16, HardDiskSize = 512, GPUMemorySize = 4, Price = 87000, Quantity = 28 },
                new Computer { Code = 11105, Brand = "Dell XPS", CPUType = "Intel Core i7-13700K", CPUFrequency = 3.8, RamSize = 64, HardDiskSize = 4000, GPUMemorySize = 24, Price = 320000, Quantity = 19 },
                new Computer { Code = 11106, Brand = "MSI Gaming", CPUType = "AMD Ryzen 5 5600X", CPUFrequency = 3.7, RamSize = 16, HardDiskSize = 1000, GPUMemorySize = 8, Price = 120000, Quantity = 8 }
            };

            Console.WriteLine("Введите название процессора:");
            List<Computer> comp1 = computers.Where(x => x.CPUType == Console.ReadLine()).ToList();
            Print(comp1);

            Console.WriteLine("Введите минимальный объем RAM:");
            List<Computer> comp2 = computers.Where(x => x.RamSize >= Convert.ToInt32(Console.ReadLine())).ToList();
            Print(comp2);

            List<Computer> comp3 = computers.OrderBy(x => x.Price).ToList();
            Print(comp3);

            IEnumerable<IGrouping<string, Computer>> comp4 = computers.GroupBy(x => x.CPUType);
            foreach (IGrouping<string, Computer> gr in comp4)
            {
                Console.WriteLine(gr.Key);
                foreach (Computer computer in gr)
                {
                    Console.WriteLine($"ID{computer.Code}; {computer.Brand} {computer.CPUType} {computer.CPUFrequency}GHZ;");
                }
            }

            Computer comp5 = computers.OrderByDescending(x => x.Price).FirstOrDefault();
            Console.WriteLine($"Самый дешевый компьютер:\nID{comp5.Code}; {comp5.Brand} {comp5.CPUType} {comp5.CPUFrequency}GHZ; RAM {comp5.RamSize}Gb; GPU {comp5.GPUMemorySize}Gb; Цена {comp5.Price}; Колв-во {comp5.Quantity} шт.");
            Computer comp6 = computers.OrderByDescending(x => x.Price).LastOrDefault();
            Console.WriteLine($"Самый дорогой компьютер:\nID{comp6.Code}; {comp6.Brand} {comp6.CPUType} {comp6.CPUFrequency}GHZ; RAM {comp6.RamSize}Gb; GPU {comp6.GPUMemorySize}Gb; Цена {comp6.Price}; Колв-во {comp6.Quantity} шт.");

            Console.WriteLine(computers.Any(x => x.Quantity >= 30) ? "Есть в количестве от 30шт и более" : "Нет модели компьютера количеством более 30шт");
        }
        static void Print(List<Computer> computers)
        {
            foreach (Computer computer in computers)
            {
                Console.WriteLine($"ID{computer.Code}; {computer.Brand} {computer.CPUType} {computer.CPUFrequency}GHZ; RAM {computer.RamSize}Gb; GPU {computer.GPUMemorySize}Gb; Цена {computer.Price}; Колв-во {computer.Quantity} шт.");
            }
            Console.WriteLine();
        }
    }
}
