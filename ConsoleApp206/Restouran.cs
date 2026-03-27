using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp206
{
   sealed internal class Restouran
    {
        private string[] food;
        private int[] price;
        private int tt;

        public Restouran(int count)
        {
            fill_data();
            food = new string[count];
            price = new int[count];
        }
        private void fill_data()
        {
            for (int i = 0; i < food.Length; i++)
            {
                Console.Clear();
                Console.WriteLine($"the male number {i+ 1}");
                Console.Write("name food :");
                food[i] = Console.ReadLine();
                Console.Write("price :");
                price[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        private void fill_price()
        {
            for (int i = 0; i < price.Length; i++)
            {
                price[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        public Restouran(string[] food_send)
        {
            food = food_send;
            price = new int[food_send.Length];
            fill_price();
        }
        public Restouran(string[] food_send, int[] price_Send)
        {
            food = food_send;
            price = price_Send;
        }
        public void print_menu()
        {
            Console.WriteLine("< the menu >");
            for (int i = 0; i < food.Length; i++)
            {
                Console.WriteLine($"food :{food[i]} \t price : {price[i]}$");
            }
        }
        public void order()
        {
            Console.WriteLine("what do you want eat ? ");
            string or = Console.ReadLine();
            for (int i = 0; i < food.Length; i++)
            {
                if (or == food[i])
                {
                    tt += price[i];
                }
            }
        }
        public void printBill()
        {
            Console.WriteLine($"the total is {tt}$ ");
        }
    }
}
