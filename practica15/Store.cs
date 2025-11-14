using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica15
{
    interface IPrice
    {
        double Price();
    }
    interface IWarrant
    {
        int Warrant();
    }
    class Phone : IPrice, IWarrant
    {
        private double price;
        private int warrant;
        public Phone(double price, int warrant)
        {
            this.price = price;
            this.warrant = warrant;
        }
        public double Price()
        {
            return price;
        }
        public int Warrant()
        {
            return warrant;
        }
    }
    class Laptop : IPrice
    {
        private double price;
        public Laptop(double price)
        {
            this.price = price;
        }
        public double Price()
        {
            return price;
        }
    }
}
