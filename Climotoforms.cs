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
    public partial class Climotoforms : Form
    {
        public Climotoforms()
        {
            InitializeComponent();
        }

        public static int n = 0;

   
        private void FieldForm_Fill()
        {
            textBox1.Text = Main.ds.Tables["Климотоформы"].Rows[n]["id"].ToString();
            textBox2.Text = Main.ds.Tables["Климотоформы"].Rows[n]["name"].ToString();
            textBox3.Text = Main.ds.Tables["Климотоформы"].Rows[n]["description"].ToString();
    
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
            Main.Table_Fill("Климотоформы", "Select * from climotoforms");


            if (Main.ds.Tables["Климотоформы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Климотоформы"].Rows.Count) n++;
            if (Main.ds.Tables["Климотоформы"].Rows.Count > n)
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
            n = Main.ds.Tables["Климотоформы"].Rows.Count;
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
            if (Main.ds.Tables["Климотоформы"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql;
            if (n < Main.ds.Tables["Климотоформы"].Rows.Count)
            {
                sql = "Update climotoforms set \"name\" = '" + textBox2.Text + "' ,\"description\" = '" + textBox3.Text + "' where id= '" + textBox1.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.ds.Tables["Климотоформы"].Rows[n].ItemArray = new object[] { textBox1.Text, textBox2.Text, textBox3.Text };
                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
            }
            else
            {
                sql = "Insert into climotoforms (\"id\" , \"name\", \"description\") values('" + Main.GenerateUid8() + "' , '" + textBox2.Text + "' , '" + textBox3.Text + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                textBox1.Enabled = false;

                Main.ds.Tables["Климотоформы"].Rows.Add(new object[] { textBox1.Text, textBox2.Text });
                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
                Main.Table_Fill("Климотоформы", "Select * from climotoforms order by id");


                if (Main.ds.Tables["Климотоформы"].Rows.Count > n)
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


            string sql = "Delete from climotoforms where id='" + textBox1.Text + "'";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Климотоформы"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Климотоформы"].Rows.Count > n)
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
