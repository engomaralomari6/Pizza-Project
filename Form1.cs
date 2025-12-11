using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Windows.Forms;
namespace Pizza_Project
{
    public partial class Form1:Form
    {
        public Form1()
        {
            InitializeComponent();
            WireEvents();
        }
        void WireEvents()
        {
            Small.CheckedChanged += Small_CheckedChanged;
            Medium.CheckedChanged += Medium_CheckedChanged;
            Large.CheckedChanged += Large_CheckedChanged;

            Thin.CheckedChanged+= Thin_CheckedChanged;
            Think.CheckedChanged += Think_CheckedChanged;

            Chess.CheckedChanged += Topping_CheckedChanged;
            Onion.CheckedChanged += Topping_CheckedChanged;
            Mushrooms.CheckedChanged += Topping_CheckedChanged;
            Olives.CheckedChanged += Topping_CheckedChanged;
            Tomato.CheckedChanged += Topping_CheckedChanged;
            Green.CheckedChanged += Topping_CheckedChanged;


            EatIn.CheckedChanged += EatIn_CheckedChanged;
            EatOut.CheckedChanged += EatOut_CheckedChanged;

            Price.Click += Price_Click;
            button1.Click += button1_Click;
            button2.Click += button2_Click;

        }
        private void Topping_CheckedChanged(object sender, EventArgs e)
        {
            RefreshToppingsText(); 
            UpdateTotalPrice();   
        }

        private void Small_CheckedChanged(object sender,EventArgs e)
        {

            if (Small.Checked) Size.Text = Small.Text;
            UpdateTotalPrice();
        }

        private void Medium_CheckedChanged(object sender, EventArgs e)
        {

            if (Medium.Checked) Size.Text = Medium.Text;
            UpdateTotalPrice();
        }
        private void Large_CheckedChanged(object sender, EventArgs e)
        {

            if (Large.Checked) Size.Text = Large.Text;
            UpdateTotalPrice();
        }
        private void Thin_CheckedChanged(object sender, EventArgs e)
        {

            if (Thin.Checked) Crust.Text = Thin.Text;
            UpdateTotalPrice();

        }
        private void Think_CheckedChanged(object sender, EventArgs e)
        {

            if (Think.Checked) Crust.Text = Think.Text;
            UpdateTotalPrice();

        }
        void RefreshToppingText()
        {
            UpdateTotalPrice();
        }
        void RefreshToppingsText()
        {
            var list = new List<string>();
            if (Chess.Checked) list.Add(Chess.Text);
            if (Onion.Checked) list.Add(Onion.Text);
            if (Mushrooms.Checked) list.Add(Mushrooms.Text);
            if (Olives.Checked) list.Add(Olives.Text);
            if (Tomato.Checked) list.Add(Tomato.Text);
            if (Green.Checked) list.Add(Green.Text);

            Topping.Text = string.Join(", ", list);
        }
        private void EatIn_CheckedChanged(object sender, EventArgs e)
        {

            if (EatIn.Checked) WhereToEat.Text = EatIn.Text;
            UpdateTotalPrice();

        }
        private void EatOut_CheckedChanged(object sender, EventArgs e)
        {

            if (EatOut.Checked) WhereToEat.Text = EatOut.Text;
            UpdateTotalPrice();

        }
        float GetSelectedSize()
        {
            if (Small.Checked) return Convert.ToSingle(Small.Tag);
            if (Medium.Checked) return Convert.ToSingle(Medium.Tag);
            if (Large.Checked) return Convert.ToSingle(Large.Tag);
            return 0f;
        }
        float GetSelectedCrust()
        {
            if (Thin.Checked) return Convert.ToSingle(Thin.Tag);
            if (Think.Checked) return Convert.ToSingle(Think.Tag);
            return 0f;
        }
        float CalculateToppingPrice()
        {
            float Price = 0;
            if (Chess.Checked) Price += Convert.ToSingle(Chess.Tag);
            if (Onion.Checked) Price += Convert.ToSingle(Onion.Tag);
            if (Olives.Checked) Price += Convert.ToSingle(Olives.Tag);
            if (Mushrooms.Checked) Price += Convert.ToSingle(Mushrooms.Tag);
            if (Tomato.Checked) Price += Convert.ToSingle(Tomato.Tag);
            if (Green.Checked) Price += Convert.ToSingle(Green.Tag);
            return Price;
        }
        float GetPriceofPiece()
        {
            float Price =((float)numericUpDown1.Value) ;
            
                return Price;
        }
        float CalculateTotalPrice()
        {
            float FinalPrice = 0;
            for(int i = 0;i<((int)GetPriceofPiece());i++)
           FinalPrice+=  (GetSelectedCrust() + GetSelectedSize() + CalculateToppingPrice());
            return FinalPrice;
        }

        void UpdateTotalPrice()
        {
            Price.Text = "$" + CalculateTotalPrice().ToString();
        }
        private void Price_Click(object sender , EventArgs e)
        {
            UpdateTotalPrice();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure that you want to send the order?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order placed successfully");
                groupBox1.Enabled = false;
                groupBox2.Enabled = false;
                groupBox3.Enabled = false;
                groupBox4.Enabled = false;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Small.Checked = Medium.Checked = Large.Checked = Thin.Checked = Think.Checked = Chess.Checked = Olives.Checked = Tomato.Checked = Onion.Checked = Mushrooms.Checked = Green.Checked = false;
            Size.Text = Crust.Text = Topping.Text = WhereToEat.Text ="";
         Price.Text = "$0";
            UpdateTotalPrice();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}

