using System.Drawing;

namespace Lab3
{
    class Trapeze
    {
        public static int Count = 0; // Лічильник
        int a, b, h, x, y; // Основи, висота, координати
        Color col;

        public Trapeze() 
        {
            a = b = h = x = y = 0;
            col = Color.Black;
            Count++;
        }

        public Trapeze(int a, int b, int h, int x, int y, Color col) 
        {
            this.a = a; this.b = b; this.h = h;
            this.x = x; this.y = y;
            this.col = col;
            Count++; 
        }

        public void Draw(Graphics g)
        {
            Pen p = new Pen(col, 2);
            // Розрахунок точок трапеції
            Point[] pts = {
                new Point(x - a/2, y),
                new Point(x + a/2, y),
                new Point(x + b/2, y + h),
                new Point(x - b/2, y + h)
            };
            g.DrawPolygon(p, pts); // межі
        }
    }
}