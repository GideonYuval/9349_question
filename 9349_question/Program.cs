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
            Queue<Order> ret = new Queue<Order>();
            while (!qOrder.IsEmpty()) //external loop
            {
                int id = qOrder.Head().GetID();
                int count = 0;
                Queue<Order> tmp = new Queue<Order>(); //holds orders with non matching id's

                while (!qOrder.IsEmpty()) //internal
                {
                    //if id is like the head, update count and remove. else - put to temp
                    Order o = qOrder.Remove();
                    if (o.GetID() == id)
                        count += o.GetCount();
                    else
                        tmp.Insert(o);
                }
                //restore qOrder from tmp
                while (!tmp.IsEmpty())
                    qOrder.Insert(tmp.Remove());


                ret.Insert(new Order(id, count)); //add to returned Q
            }

            return ret;
        }

        //this is O(n^2)

        static Queue<int> PreferredClient(Queue<Order> qOrder) //סעיף ב
        {
            Queue<int> ret = new Queue<int>(); //counts the customers with count >=10, then the rest
            Queue<Order> united = UniteOrders(qOrder); //unite orders
            Queue<Order> tmp = new Queue<Order>(); //to hold the non-preferred

            while (!united.IsEmpty())
            {
                Order o = united.Remove();
                if (o.GetCount() >= 10) ret.Insert(o.GetCount());
                else tmp.Insert(o);
            }

            while (!tmp.IsEmpty())
            {
                Order o = tmp.Remove();
                ret.Insert(o.GetCount());
            }

            return ret;
        }

        //O(n^2)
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
