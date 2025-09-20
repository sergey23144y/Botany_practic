using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Botany
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                textBox2.UseSystemPasswordChar = false;
            else
                textBox2.UseSystemPasswordChar = true;
        }

        private void tabPage1_Paint(object sender, PaintEventArgs e)
        {
            string sql = "Select plants.id AS \"Код\", " +
                "plants.name AS \"Название Растения\", " +
                "plants.name_latin AS \"Латинское Название\", " +
                "trophomorphs.name AS \"Трофоморфизм\", " +
                "zenomorphs.name AS \"Зеноморфизм\", " +
                "geomorphs.name AS \"Геоморфизм\", " +
                "hydromorphs.name AS \"Гидроморфизм\", " +
                "life_forms.name AS \"Форма Жизни\", " +
                "families.name AS \"Семейство\", " +
                "biomorphs.name AS \"Биоморфизм\", " +
                "climotoforms.name AS \"Климотоформа\" FROM plants " +
                "LEFT JOIN trophomorphs ON plants.trophomorphs_id = trophomorphs.id " +
                "LEFT JOIN zenomorphs ON plants.zenomorphs_id = zenomorphs.id " +
                "LEFT JOIN geomorphs ON plants.geomorphs_id = geomorphs.id " +
                "LEFT JOIN hydromorphs ON plants.hydromorphs_id = hydromorphs.id " +
                "LEFT JOIN life_forms ON plants.life_form_id = life_forms.id " +
                "LEFT JOIN families ON plants.family_id = families.id " +
                "LEFT JOIN biomorphs ON plants.biomorphs_id = biomorphs.id " +
                "LEFT JOIN climotoforms ON plants.climotoforms_id = climotoforms.id; ";               
            Main.Table_Fill("Главная", sql);
            Main.ds.Tables["Главная"].DefaultView.Sort = "Код";

            dataGridView1.DataSource = Main.ds.Tables["Главная"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            dataGridView1.ScrollBars = ScrollBars.Horizontal; 

     
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0) 
                {
                    column.ReadOnly = true;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin")
            {
                if (textBox2.Text == "admin")
                {

                    BD bd = new BD();
                    Main.tabControl1.TabPages.RemoveAt(0);
                    Main.tabControl1.Controls.Add(bd.tabControl1.TabPages[0]);
                }
                else {
                    MessageBox.Show("Неправильный пароль");
                }
            }
        }


    }
}
