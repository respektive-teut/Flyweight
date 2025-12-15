using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public class CloudParam
    {
        public Bitmap pic;

        public CloudParam()
        {
            pic = new Bitmap("cloud1.png");
        }
    }

    public class CloudParam1 : CloudParam
    {
        public CloudParam1()
        {
            pic = new Bitmap("cloud2.png"); 
        }
    }

    public class CloudParam2 : CloudParam
    {
        public CloudParam2()
        {
            pic = new Bitmap("cloud3.png");
        }
    }
}
