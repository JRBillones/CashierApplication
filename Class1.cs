using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItemNamespace
{
    public class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        private double total_price;

        public Item(string name, double price, int quantity)
        {
            this.item_name = name;
            this.item_price = price;
            this.item_quantity = quantity;
            this.total_price = price * quantity;
        }
        public double getTotalPrice()
        {
            return this.total_price;
        }
        public virtual void setPayment(double amount)
        {
            double change = amount - this.total_price;

        }

    }
    public class DiscountedItem : Item

    {

        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

        public DiscountedItem(string name, double price, int quantity, double discount) : base(name, price, quantity)
        {
            this.item_discount = discount;
        }

        public double getTotalPrice()
        {

            discounted_price = item_price * (item_discount * 0.01);
            return (item_price - discounted_price) * item_quantity;
        }

        public override void setPayment(double amount)
        {
            double change = payment_amount - item_price;
        }
        public double getChange()
        {
            return change;
        }

    }

}


