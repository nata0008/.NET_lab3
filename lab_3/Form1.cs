using System;
using System.Drawing;
using System.Windows.Forms;
using Lab3; // Підключаємо простір імен класу Trapeze

namespace lab_3
{
    public partial class Form1 : Form
    {
        // Початкові параметри
        int a = 30, b = 60, h = 30, x = 80, y = 80;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Створення об'єкта
            Trapeze myTrapeze = new Trapeze(a, b, h, x, y, Color.Purple);

            // Малювання
            Graphics g = CreateGraphics();
            myTrapeze.Draw(g);

            // Зміна параметрів для наступної фігури
            a += 10;
            b += 12;
            h += 8;
            x += 25;
            y += 15;

            this.Text = "Фігур: " + Trapeze.Count;
        }
    }
}