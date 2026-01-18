using Laba2CSharp2;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProgrammingCSharpLaba2
{
    internal class Program
    {
        const double g = 9.81;
        static async Task Main(string[] args)
        {
            double r = 1.0;    // Длина пружины в метрах
            double k = 10.0;   // Коэффициент жесткости пружины (Н/м)
            double m = 0.5;    // Масса груза (кг)
            double dy = 0.2;   // Начальное смещение пружины (м)
            double tMax = 10;  // Время моделирования (сек)
            double dt = 0.05;  // Шаг по времени (сек)

            Simulate(r, k, m, dy, tMax, dt);

            //UsingLINQ();
            //Console.WriteLine();
            //UsingLambda();
            //Console.WriteLine();
            //UsingListAndLinkedList();
            //Console.WriteLine();
            Console.WriteLine("Complite");
        }


        static double Acceleration(double y, double r, double k, double m)
        {
            // Ускорение по формуле: a = (-k/m) * (y - r) - g
            return (-k / m) * (y - r) - g;
        }
        public static void Simulate(double r, double k, double m, double dy, double tMax, double dt)
        {
            double t = 0.0;
            double y = r + dy;  // Начальное положение (оттянутая пружина)
            double v = 0.0;     // Начальная скорость

            Console.WriteLine("t (s)\t y (m)\t v (m/s)");

            while (t <= tMax)
            {
                Console.WriteLine($"{t:F2}\t {y:F4}\t {v:F4}");

                // Вычисляем ускорение
                double a = Acceleration(y, r, k, m);

                // Метод Эйлера для обновления скорости и положения
                v += a * dt;
                y += v * dt;

                t += dt;
            }
        }

            



        public static void UsingLINQ()
        {
            ClassTask3 task3Class = new ClassTask3();
            Stopwatch sw = new Stopwatch();
            sw.Start();
            Console.WriteLine($"результат через for: {task3Class.TaskFor()} - время: {sw.Elapsed.ToString()}");
            sw.Stop();
            sw.Reset();
            sw.Start();
            Console.WriteLine($"результат через foreach: {task3Class.TaskForeach()} - время: {sw.Elapsed.ToString()}");
            sw.Stop();
            sw.Reset();
            sw.Start();
            Console.WriteLine($"результат через запрос LINQ: {task3Class.TaskLINQ1()} - время: {sw.Elapsed.ToString()}");
            sw.Stop();
            sw.Reset();
            sw.Start();
            Console.WriteLine($"результат через расширенный метод LINQ: {task3Class.TaskLINQ2()} - время: {sw.Elapsed.ToString()}");
            sw.Stop();
        }
        public static void UsingLambda()
        {
            ClassArrayInt cai = new ClassArrayInt();
            int[] array = cai.Generate();
            int ch = 0, nch = 0;
            var subtract = (int i, int del, in int[] arr) =>
            {
                if (i % 2 == del) return 1;
                else return 0;
            };
            foreach (int i in array)
            {
                ch += subtract(i, 0, array);
                nch += subtract(i, 1, array);
            }
            Console.WriteLine($"В массиве {ch} четных значений и {nch} нечетных.");
        }
        static int Method(int i, int del, int[] arr)
        {
            int rez = 0;
            foreach(var a in arr)
            {
                if (i % 2 == del) rez = 1;
                else rez= 0;
            }
            return rez;
        }
        public static void UsingListAndLinkedList()
        {
            //DateTime dtStart = DateTime.Now;
            Stopwatch sw = new Stopwatch();
            List<int> list = new List<int>();
            LinkedList<int> linked = new LinkedList<int>();
            ClassList cl = new ClassList();
            ClassLinkedList cll = new ClassLinkedList();
            sw.Start();
            list = cl.Generate();
            sw.Stop();
            //DateTime dtList = DateTime.Now;
            Console.WriteLine("Generate List: " + (sw.Elapsed.ToString()));
            sw.Reset();
            sw.Start();
            linked = cll.Generate();
            sw.Stop();
            //DateTime dtLinkedList = DateTime.Now;
            Console.WriteLine("Generate LinkedList: " + (sw.Elapsed.ToString()));
            //await OutputToFile(list, "List.txt");
            //await OutputToFile(linked, "LinkedList.txt");
            //DateTime dtEndGenerate = DateTime.Now;
            sw.Reset();
            sw.Start();
            cl.Sort(list);
            sw.Stop();
            //DateTime dtSortList = DateTime.Now;
            Console.WriteLine("Sort List: " + (sw.Elapsed.ToString()));
            sw.Reset();
            sw.Start();
            cll.Sort(linked);
            sw.Stop();
            //DateTime dtSortLinkedList = DateTime.Now;
            Console.WriteLine("Sort LinkedList: " + (sw.Elapsed.ToString()));
            sw.Stop();
            //await OutputToFile(list, "SortedList.txt");
            //await OutputToFile(linked, "SortedLinkedList.txt");
        }

        public static async Task OutputToFile(List<int> list, string pat)
        {
            string result = "";
            foreach (int i in list)
            {
                result += i.ToString() + "   ";
            }
            string path = @"C:\Users\Sssof\source\repos\Labacsharp1.1\" + pat;
            using (StreamWriter writer = new StreamWriter(path, false))
            {
                await writer.WriteLineAsync(result);
            }
        }

        public static async Task OutputToFile(LinkedList<int> list, string pat)
        {
            string result = "";
            string path = @"C:\Users\Sssof\source\repos\Labacsharp1.1\" + pat;
            foreach (int i in list)
            {
                result += i.ToString() + "   ";
            }
            using (StreamWriter writer = new StreamWriter(path, false))
            {
                await writer.WriteLineAsync(result);
            }
        }
    }
}
