using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public class Cloud
    {
        private Point p;
        private int w, h;
        private CloudParam param;

        public Cloud(int x, int y, CloudParam cloudParam)
        {
            p = new Point(x, y);
            w = 100;
            h = 60;
            param = cloudParam;
        }

        public void Draw(Graphics g)
        {
            g.DrawImage(param.pic, new Rectangle(p.X, p.Y, w, h));
        }

        public void Move(int dx, int dy)
        {
            p.X += dx;
            p.Y += dy;

            if (p.X > 800) p.X = -w;
            if (p.Y > 450) p.Y = 0;
        }
    }
}
