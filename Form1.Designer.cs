namespace Pizza_Project
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

       
      
       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

       
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Large = new System.Windows.Forms.RadioButton();
            this.Medium = new System.Windows.Forms.RadioButton();
            this.Small = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Think = new System.Windows.Forms.RadioButton();
            this.Thin = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.Mushrooms = new System.Windows.Forms.CheckBox();
            this.Tomato = new System.Windows.Forms.CheckBox();
            this.Green = new System.Windows.Forms.CheckBox();
            this.Olives = new System.Windows.Forms.CheckBox();
            this.Onion = new System.Windows.Forms.CheckBox();
            this.Chess = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.EatOut = new System.Windows.Forms.RadioButton();
            this.EatIn = new System.Windows.Forms.RadioButton();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.WhereToEat = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.Price = new System.Windows.Forms.Label();
            this.Crust = new System.Windows.Forms.Label();
            this.Topping = new System.Windows.Forms.Label();
            this.Size = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
           
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(404, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(612, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "MAKE YOUR PIZZA";
          
            this.groupBox1.Controls.Add(this.Large);
            this.groupBox1.Controls.Add(this.Medium);
            this.groupBox1.Controls.Add(this.Small);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(67, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 178);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Size";
          
            this.Large.AutoSize = true;
            this.Large.Location = new System.Drawing.Point(24, 130);
            this.Large.Name = "Large";
            this.Large.Size = new System.Drawing.Size(96, 33);
            this.Large.TabIndex = 2;
            this.Large.TabStop = true;
            this.Large.Tag = "50";
            this.Large.Text = "Large";
            this.Large.UseVisualStyleBackColor = true;
            this.Large.CheckedChanged += new System.EventHandler(this.Large_CheckedChanged);
           
            this.Medium.AutoSize = true;
            this.Medium.Location = new System.Drawing.Point(24, 81);
            this.Medium.Name = "Medium";
            this.Medium.Size = new System.Drawing.Size(121, 33);
            this.Medium.TabIndex = 1;
            this.Medium.TabStop = true;
            this.Medium.Tag = "40";
            this.Medium.Text = "Medium";
            this.Medium.UseVisualStyleBackColor = true;
            this.Medium.CheckedChanged += new System.EventHandler(this.Medium_CheckedChanged);
            
            this.Small.AutoSize = true;
            this.Small.Location = new System.Drawing.Point(24, 33);
            this.Small.Name = "Small";
            this.Small.Size = new System.Drawing.Size(95, 33);
            this.Small.TabIndex = 0;
            this.Small.TabStop = true;
            this.Small.Tag = "30";
            this.Small.Text = "Samll";
            this.Small.UseVisualStyleBackColor = true;
            this.Small.CheckedChanged += new System.EventHandler(this.Small_CheckedChanged);
           
            this.groupBox2.Controls.Add(this.Think);
            this.groupBox2.Controls.Add(this.Thin);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(67, 269);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 178);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Crust Type";
          
            this.Think.AutoSize = true;
            this.Think.Location = new System.Drawing.Point(24, 81);
            this.Think.Name = "Think";
            this.Think.Size = new System.Drawing.Size(156, 33);
            this.Think.TabIndex = 1;
            this.Think.Tag = "10";
            this.Think.Text = "Think Crust";
            this.Think.UseVisualStyleBackColor = true;
            this.Think.CheckedChanged += new System.EventHandler(this.Think_CheckedChanged);
          
            this.Thin.AutoSize = true;
            this.Thin.Checked = true;
            this.Thin.Location = new System.Drawing.Point(24, 33);
            this.Thin.Name = "Thin";
            this.Thin.Size = new System.Drawing.Size(144, 33);
            this.Thin.TabIndex = 0;
            this.Thin.TabStop = true;
            this.Thin.Tag = "0";
            this.Thin.Text = "Thin Crust";
            this.Thin.UseVisualStyleBackColor = true;
            this.Thin.CheckedChanged += new System.EventHandler(this.Thin_CheckedChanged);
           
            this.groupBox3.Controls.Add(this.Mushrooms);
            this.groupBox3.Controls.Add(this.Tomato);
            this.groupBox3.Controls.Add(this.Green);
            this.groupBox3.Controls.Add(this.Olives);
            this.groupBox3.Controls.Add(this.Onion);
            this.groupBox3.Controls.Add(this.Chess);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(473, 110);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(415, 202);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Topping";
          
            this.Mushrooms.AutoSize = true;
            this.Mushrooms.Location = new System.Drawing.Point(6, 87);
            this.Mushrooms.Name = "Mushrooms";
            this.Mushrooms.Size = new System.Drawing.Size(124, 26);
            this.Mushrooms.TabIndex = 5;
            this.Mushrooms.Tag = "5";
            this.Mushrooms.Text = "Mushrooms";
            this.Mushrooms.UseVisualStyleBackColor = true;
           
            this.Tomato.AutoSize = true;
            this.Tomato.Location = new System.Drawing.Point(6, 148);
            this.Tomato.Name = "Tomato";
            this.Tomato.Size = new System.Drawing.Size(102, 26);
            this.Tomato.TabIndex = 4;
            this.Tomato.Tag = "5";
            this.Tomato.Text = "Tomatos";
            this.Tomato.UseVisualStyleBackColor = true;
          
            this.Green.AutoSize = true;
            this.Green.Location = new System.Drawing.Point(211, 148);
            this.Green.Name = "Green";
            this.Green.Size = new System.Drawing.Size(154, 26);
            this.Green.TabIndex = 3;
            this.Green.Tag = "5";
            this.Green.Text = "Green Peppers";
            this.Green.UseVisualStyleBackColor = true;
           
            this.Olives.AutoSize = true;
            this.Olives.Location = new System.Drawing.Point(211, 87);
            this.Olives.Name = "Olives";
            this.Olives.Size = new System.Drawing.Size(82, 26);
            this.Olives.TabIndex = 2;
            this.Olives.Tag = "5";
            this.Olives.Text = "Olives";
            this.Olives.UseVisualStyleBackColor = true;
            
            this.Onion.AutoSize = true;
            this.Onion.Location = new System.Drawing.Point(211, 39);
            this.Onion.Name = "Onion";
            this.Onion.Size = new System.Drawing.Size(80, 26);
            this.Onion.TabIndex = 1;
            this.Onion.Tag = "5";
            this.Onion.Text = "Onion";
            this.Onion.UseVisualStyleBackColor = true;
           
            this.Chess.AutoSize = true;
            this.Chess.Location = new System.Drawing.Point(6, 39);
            this.Chess.Name = "Chess";
            this.Chess.Size = new System.Drawing.Size(130, 26);
            this.Chess.TabIndex = 0;
            this.Chess.Tag = "5";
            this.Chess.Text = "Extra Chess";
            this.Chess.UseVisualStyleBackColor = true;
          
            this.groupBox4.Controls.Add(this.EatOut);
            this.groupBox4.Controls.Add(this.EatIn);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(473, 339);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(293, 108);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Where To Eat ";
          
            this.EatOut.AutoSize = true;
            this.EatOut.Location = new System.Drawing.Point(166, 45);
            this.EatOut.Name = "EatOut";
            this.EatOut.Size = new System.Drawing.Size(115, 29);
            this.EatOut.TabIndex = 1;
            this.EatOut.Tag = "0";
            this.EatOut.Text = "Take Out";
            this.EatOut.UseVisualStyleBackColor = true;
            this.EatOut.CheckedChanged += new System.EventHandler(this.EatOut_CheckedChanged);
            
            this.EatIn.AutoSize = true;
            this.EatIn.Checked = true;
            this.EatIn.Location = new System.Drawing.Point(6, 45);
            this.EatIn.Name = "EatIn";
            this.EatIn.Size = new System.Drawing.Size(88, 29);
            this.EatIn.TabIndex = 0;
            this.EatIn.TabStop = true;
            this.EatIn.Tag = "0";
            this.EatIn.Text = "Eat In ";
            this.EatIn.UseVisualStyleBackColor = true;
            this.EatIn.CheckedChanged += new System.EventHandler(this.EatIn_CheckedChanged);
           
            this.groupBox5.Controls.Add(this.WhereToEat);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.Price);
            this.groupBox5.Controls.Add(this.Crust);
            this.groupBox5.Controls.Add(this.Topping);
            this.groupBox5.Controls.Add(this.Size);
            this.groupBox5.Controls.Add(this.label5);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(960, 94);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(422, 422);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Order Summary";
         
            this.WhereToEat.AutoSize = true;
            this.WhereToEat.Location = new System.Drawing.Point(135, 279);
            this.WhereToEat.Name = "WhereToEat";
            this.WhereToEat.Size = new System.Drawing.Size(52, 20);
            this.WhereToEat.TabIndex = 13;
            this.WhereToEat.Text = "Eat In";
            
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(14, 279);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(113, 20);
            this.label10.TabIndex = 12;
            this.label10.Text = "where to Eat :";
           
            this.Price.AutoSize = true;
            this.Price.Font = new System.Drawing.Font("Monotype Corsiva", 25.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Price.ForeColor = System.Drawing.Color.Red;
            this.Price.Location = new System.Drawing.Point(144, 355);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(72, 52);
            this.Price.TabIndex = 11;
            this.Price.Text = "$ 0";
            this.Price.Click += new System.EventHandler(this.Price_Click);
            
            this.Crust.AutoSize = true;
            this.Crust.Location = new System.Drawing.Point(144, 220);
            this.Crust.Name = "Crust";
            this.Crust.Size = new System.Drawing.Size(87, 20);
            this.Crust.TabIndex = 10;
            this.Crust.Text = "Thin Crust";
            this.Crust.UseWaitCursor = true;
            
            this.Topping.AutoSize = true;
            this.Topping.Location = new System.Drawing.Point(114, 121);
            this.Topping.Name = "Topping";
            this.Topping.Size = new System.Drawing.Size(94, 20);
            this.Topping.TabIndex = 9;
            this.Topping.Text = "No Topping";
           
            this.Size.AutoSize = true;
            this.Size.Location = new System.Drawing.Point(94, 42);
            this.Size.Name = "Size";
            this.Size.Size = new System.Drawing.Size(53, 20);
            this.Size.TabIndex = 8;
            this.Size.Text = "label6";
            this.Size.UseWaitCursor = true;
           
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 355);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Total Price : ";
           
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 220);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Crust Type :";
            
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Topping :";
           
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Size : ";
           
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(110, 487);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(205, 71);
            this.button1.TabIndex = 6;
            this.button1.Text = "Order Pizza";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
           
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(362, 487);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(205, 71);
            this.button2.TabIndex = 7;
            this.button2.Text = "Reset Form ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            
            this.numericUpDown1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown1.Location = new System.Drawing.Point(684, 536);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(184, 30);
            this.numericUpDown1.TabIndex = 8;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
           
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(693, 487);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 32);
            this.label6.TabIndex = 9;
            this.label6.Text = "Pieces";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Yellow;
            this.ClientSize = new System.Drawing.Size(1394, 667);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton Large;
        private System.Windows.Forms.RadioButton Medium;
        private System.Windows.Forms.RadioButton Small;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton Think;
        private System.Windows.Forms.RadioButton Thin;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox Mushrooms;
        private System.Windows.Forms.CheckBox Tomato;
        private System.Windows.Forms.CheckBox Green;
        private System.Windows.Forms.CheckBox Olives;
        private System.Windows.Forms.CheckBox Onion;
        private System.Windows.Forms.CheckBox Chess;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton EatOut;
        private System.Windows.Forms.RadioButton EatIn;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label Price;
        private System.Windows.Forms.Label Crust;
        private System.Windows.Forms.Label Topping;
        private System.Windows.Forms.Label Size;
        private System.Windows.Forms.Label WhereToEat;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label6;
    }
}

