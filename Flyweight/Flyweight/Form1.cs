using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flyweight
{
    public partial class Form1 : Form
    {

        private List<Cloud> clouds = new List<Cloud>();
        private Random r = new Random();

        private CloudParam param = new CloudParam();
        private CloudParam param1 = new CloudParam1();
        private CloudParam param2 = new CloudParam2();

        public Form1()
        {
            InitializeComponent();
            tmrMove.Start();
        }

        private void btnCloud1_Click(object sender, EventArgs e)
        {
            clouds.Add(new Cloud(r.Next(0, 700), r.Next(0, 300), param));
        }

        private void btnCloud2_Click(object sender, EventArgs e)
        {
            clouds.Add(new Cloud(r.Next(0, 700), r.Next(0, 300), param1));
        }

        private void btnCloud3_Click(object sender, EventArgs e)
        {
            CloudParam chosen = (r.Next() % 2 == 0) ? param1 : param2;
            clouds.Add(new Cloud(r.Next(0, 700), r.Next(0, 300), chosen));
        }

        private void tmrMove_Tick(object sender, EventArgs e)
        {
            Graphics g = this.CreateGraphics();
            g.Clear(this.BackColor); 

            foreach (var cloud in clouds)
            {
                cloud.Move(2, 0); 
                cloud.Draw(g);
            }

            g.Dispose();
        }
    }
}
