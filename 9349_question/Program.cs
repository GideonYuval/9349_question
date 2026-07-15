using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9349_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<Order> q = new Queue<Order>();
            q.Insert(new Order(1, 20));
            q.Insert(new Order(2, 2));
            q.Insert(new Order(1, 15));
            q.Insert(new Order(1, 30));
            q.Insert(new Order(2, 4));
            q.Insert(new Order(3, 15));

            Console.WriteLine("part A");
            Queue<Order> q1 = UniteOrders(q);
            Console.WriteLine(q1);

            Console.WriteLine("part B");
            q.Insert(new Order(1, 20));
            q.Insert(new Order(2, 2));
            q.Insert(new Order(1, 15));
            q.Insert(new Order(1, 30));
            q.Insert(new Order(2, 4));
            q.Insert(new Order(3, 15));
            Queue<int> preferred = PreferredClient(q);
            Console.WriteLine(preferred);
        }

        static Queue<Order> UniteOrders(Queue<Order> qOrder) //סעיף א
        {
            return null;
        }


        static Queue<int> PreferredClient(Queue<Order> qOrder) //סעיף ב
        {
            return null;
        }

    }

    public class Order
    {
        private int id; //customer id number
        private int count; //# of ordered products

        public Order(int id, int count)
        {
            this.id = id;
            this.count = count;
        }

        public int GetID() { return id; }
        public int GetCount() { return count; }

        public override string ToString()
        {
            return $"id = {id}, count = {count}";
        }
    }
}
