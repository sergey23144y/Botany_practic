using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Botany
{
    public partial class BD : Form
    {
        public BD()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            while (Main.tabControl1.TabCount > 0)
                Main.tabControl1.TabPages.RemoveAt(Main.tabControl1.TabCount - 1);
            LogIn login = new LogIn();
            Main.tabControl1.Controls.Add(login.tabControl1.TabPages[0]);
        }

        private void растенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Plants control = new Plants();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }



        private void пПToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Place control = new Place();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void зеноморфизмToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Zenomorphs control = new Zenomorphs();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void трофоморфизмToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Trophomorphs control = new Trophomorphs();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void геоморфизмToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Geomorphs control = new Geomorphs();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void гидроморфизмToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Hydromorphs control = new Hydromorphs();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void формаЖизниToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            LifeForm control = new LifeForm();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void семействоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Family control = new Family();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void биоморфизмToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Biomorphs control = new Biomorphs();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void климотоформаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Climotoforms control = new Climotoforms();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void трансеткаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Transetkas control = new Transetkas();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void экспУчастокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Result control = new Result();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }
    }
}
