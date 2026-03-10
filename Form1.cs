using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private int totalPrice = 0;
        private int countPizza = 0;
        private string totalMenu = "";
       
        private Dictionary<string, int> price = new Dictionary<string, int>()
        {
             { "Классическая", 150 },
             { "Темная", 175 },
             { "Пепперони", 200 },
             { "Итальянская", 250 },
             { "Сыр", 15 },
             { "Помидоры", 12 },
             { "Грибы", 10 },
             { "Оливки", 25 },
             { "Огурцы", 20 },
             { "Лук", 30 }
        };

        private Dictionary<string, int> basket = new Dictionary<string,int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void AddToCart(string name)
        {
            if (basket.ContainsKey(name))
            {
                basket[name]++;
            }
            else
            {
                basket.Add(name, 1);
            }
     
        }

        private void RemoveFromCart(string name)
        {
            if (basket.ContainsKey(name))
            {
                basket[name]--;
                if (basket[name] <= 0)
                    basket.Remove(name);
            }
        }
        private void UpdatePrice()
        {
            totalPrice = 0;
            foreach(string key in basket.Keys)
            {
                totalPrice += basket[key] * price[key];
            }
            this.text_cart.Text = totalPrice.ToString();
        }

      //  private void UpdateCart()
        //{
           // foreach (string key in basket) {
             //   totalMenu += basket[key] + " пицца: " + basket[key] * price[key]+ " р" + basket[key];
            //}

        // Методы для добавления 
        private void pb_add_classic_Click(object sender, EventArgs e)
        {
            AddToCart("Классическая");
            UpdatePrice();
        }
          
        private void pb_add_dark_Click(object sender, EventArgs e)
        {
            AddToCart("Темная");
            UpdatePrice();
        }
        private void pb_add_peperoni_Click(object sender, EventArgs e)
        {
            AddToCart("Пепперони");
            UpdatePrice();
        }
        private void pb_add_italian_Click(object sender, EventArgs e)
        {
            AddToCart("Итальянская"); 
            UpdatePrice();
        }

        //удаление
        private void pb_delete_classic_Click(object sender, EventArgs e)
        {
            RemoveFromCart("Классическая");
            UpdatePrice();
        }

        private void pb_delete_dark_Click(object sender, EventArgs e)
        {
            RemoveFromCart("Темная");
            UpdatePrice();
        }
        private void pb_delete_peperoni_Click(object sender, EventArgs e)
        {
            RemoveFromCart("Пепперони");
            UpdatePrice();
        }
        private void pb_delete_italian_Click(object sender, EventArgs e)
        {
            RemoveFromCart("Итальянская"); 
            UpdatePrice();
        }


        // Методы для ингредиентов
        
        private void pb_add_cheese_Click(object sender, EventArgs e)
        {
            AddToCart("Сыр");
            UpdatePrice();
            this.text_cheese.Text = basket["Сыр"].ToString();
        }
        private void pb_add_tomato_Click(object sender, EventArgs e)
        {
            AddToCart("Помидоры");
            UpdatePrice();
        }
        private void pb_add_mushrooms_Click(object sender, EventArgs e)
        {
            AddToCart("Грибы");
            UpdatePrice();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RemoveFromCart("Сыр");
            UpdatePrice();
        }
    }
}
