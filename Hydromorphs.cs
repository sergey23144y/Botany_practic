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
    public partial class Hydromorphs : Form
    {
        public Hydromorphs()
        {
            InitializeComponent();
        }

        public static int n = 0;

   
        private void FieldForm_Fill()
        {
            textBox1.Text = Main.ds.Tables["Гидроморфы"].Rows[n]["id"].ToString();
            textBox2.Text = Main.ds.Tables["Гидроморфы"].Rows[n]["name"].ToString();
            textBox3.Text = Main.ds.Tables["Гидроморфы"].Rows[n]["description"].ToString();
    
            textBox1.Enabled = false;
        }

        private void FieldForm_Clear()
        {
            textBox1.Text = "0";
            textBox2.Text = "";
            textBox3.Text = "";
  
            textBox1.Enabled = false;
            textBox1.Focus();
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            Main.Table_Fill("Гидроморфы", "Select * from hydromorphs");


            if (Main.ds.Tables["Гидроморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Гидроморфы"].Rows.Count) n++;
            if (Main.ds.Tables["Гидроморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            else
            {
                FieldForm_Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FieldForm_Clear();
            n = Main.ds.Tables["Гидроморфы"].Rows.Count;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (n > 0)
            {
                n--; FieldForm_Fill();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Main.ds.Tables["Гидроморфы"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql;
            if (n < Main.ds.Tables["Гидроморфы"].Rows.Count)
            {
                sql = "Update hydromorphs set \"name\" = '" + textBox2.Text + "' ,\"description\" = '" + textBox3.Text + "' where id= '" + textBox1.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.ds.Tables["Гидроморфы"].Rows[n].ItemArray = new object[] { textBox1.Text, textBox2.Text, textBox3.Text };
                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
            }
            else
            {
                sql = "Insert into hydromorphs (\"id\" , \"name\", \"description\") values('" + Main.GenerateUid8() + "' , '" + textBox2.Text + "' , '" + textBox3.Text + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                textBox1.Enabled = false;

                Main.ds.Tables["Гидроморфы"].Rows.Add(new object[] { textBox1.Text, textBox2.Text });
                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
                Main.Table_Fill("Гидроморфы", "Select * from hydromorphs order by id");


                if (Main.ds.Tables["Гидроморфы"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "Вы точно хотите удалить из справочника квалификацию с кодом " + textBox1.Text + "?";
            string caption = "Удаление абонемента";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }


            string sql = "Delete from hydromorphs where id='" + textBox1.Text + "'";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Гидроморфы"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Гидроморфы"].Rows.Count > n)
                FieldForm_Fill();
            else
                FieldForm_Clear();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Main.tabControl1.Controls.Remove(Main.tabControl1.SelectedTab);
        }


    }
}
