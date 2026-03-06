using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace pr13_Yanitzki
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add(4.5);
            list.Add(18);
            list.AddRange(new string[] { "Студент", "Петров" });

            foreach (object e in list)
            {
                Console.WriteLine(e);
            }

            list.RemoveAt(0);
            list.Reverse();
            Console.WriteLine(list[1]);
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }

            ArrayList list2 = new ArrayList();
            list2.AddRange(new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" });
            int n1;
            do
            {
                Console.WriteLine("Введите n1");
                n1 = Convert.ToInt32(Console.ReadLine());
            } while (n1 < 0 || n1 > list.Count);
            list.InsertRange(n1, list2);
            int k;
            do
            {
                Console.WriteLine("Сколько элементов удалить");
                k = Convert.ToInt32(Console.ReadLine());
            } while (k > list.Count);
            int n = n1 / 2;
            list.RemoveRange(n, k);
            Console.WriteLine("Список после удаления k элементов");
            foreach (object e in list)
            {
                Console.WriteLine(e);
            }
            Console.ReadKey();
        }
    }
}
