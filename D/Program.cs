using D.Classes;
using System;
using System.Collections.Generic;
using Enums;
namespace D
{
    internal class Program
    {
        static void BuildHierarchy(Sotrudnik supervisor, List<Sotrudnik> subordinates)
        {
            foreach (var subordinate in subordinates)
            {
                subordinate.Supervisor = supervisor;
                supervisor.Subordinates.Add(subordinate);
            }
        }
        static void DistributeTask(Sotrudnik from, Task task, Sotrudnik to)
        {
            Console.WriteLine($"От {from.Name} ({from.Post}) даётся задача:");
            Console.WriteLine($"«{task.Problem}»");
            Console.WriteLine($"Сотруднику: {to.Name} ({to.Post})");

            if (to.VziatTask(task) && to.MySupervisor(from))
            {
                Console.WriteLine("Берет Задачу\n");
            }
            else
            {
                if (!to.VziatTask(task))
                    Console.WriteLine("Отказ: не подходит тип задачи");
                else if (!to.MySupervisor(from))
                    Console.WriteLine("Отказ: не прямое руководство");
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            GeneralDirector Timur = new GeneralDirector { Name="Тимур", Post="Генеральный директор"};
            Director Rashid = new Director { Name = "Рашид", Post = "Финансовый директор" };
            Director Ilham = new Director { Name = "О Ильхам", Post = "Директор по автоматизации" };
            Accountant Lukas = new Accountant { Name = "Лукас", Post = "Главный бухгалтер" };
            HeadDep Orkadiy = new HeadDep { Name = "Оркадий", Post = "Начальник IT отдела" };
            ZamHeadDep Volodya = new ZamHeadDep { Name = "Володя", Post = "Зам.начальника IT" };
            HeadDep Sergey = new HeadDep { Name = "Сергей", Post = "Главный разработчик" };
            HeadDep Ilshat = new HeadDep { Name = "Ильшат", Post = "Главный системщик" };
            ZamHeadDep Lyaysan = new ZamHeadDep { Name = "Ляйсан", Post = "Зам.разработчика" };
            ZamHeadDep Ivanich = new ZamHeadDep { Name = "Иваныч", Post = "Зам.системщика" };
            Developer Marat = new Developer { Name = "Марат", Post = "Разработчик" };
            Developer Dina = new Developer { Name = "Дина", Post = "Разработчик" };
            Developer Ildar = new Developer { Name = "Ильдар", Post = "Разработчик" };
            Developer Anton = new Developer { Name = "Антон", Post = "Разработчик" };
            SystemAdmin Ilya = new SystemAdmin { Name = "Илья", Post = "Системщик" };
            SystemAdmin Vitya = new SystemAdmin { Name = "Витя", Post = "Системщик" };
            SystemAdmin Zhenya = new SystemAdmin { Name = "Женя", Post = "Системщик" };
            BuildHierarchy(Timur, new List<Sotrudnik> { Rashid, Ilham });
            BuildHierarchy(Rashid, new List<Sotrudnik> { Lukas });
            BuildHierarchy(Ilham, new List<Sotrudnik> { Orkadiy, Volodya });
            BuildHierarchy(Orkadiy, new List<Sotrudnik> { Sergey, Ilshat });
            BuildHierarchy(Ilshat, new List<Sotrudnik> { Ivanich });
            BuildHierarchy(Ivanich, new List<Sotrudnik> { Ilya, Vitya, Zhenya });
            BuildHierarchy(Sergey, new List<Sotrudnik> { Lyaysan });
            BuildHierarchy(Lyaysan, new List<Sotrudnik> { Marat, Dina, Ildar, Anton });
            var tasks = new List<Task>
        {
            new Task { Problem = "Написать программу для автоматизации бухгалтерии", Type = TypeTask.Development },
            new Task { Problem = "Починить сервер в бухгалтерии", Type = TypeTask.Systems },
            new Task { Problem = "Подготовить отчет по IT отделу", Type = TypeTask.Menegmant },
            };
            DistributeTask(Timur, tasks[0], Marat);
            DistributeTask(Timur, tasks[1], Ilya);
            DistributeTask(Timur, tasks[2], Rashid);
            DistributeTask(Ilham, tasks[2], Vitya);
            DistributeTask(Ilham, tasks[0], Dina);
            DistributeTask(Ilham, tasks[1], Orkadiy);
            Console.ReadKey();
        }
    }
}
