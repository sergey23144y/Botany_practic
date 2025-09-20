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
    public partial class Plants : Form
    {
        public Plants()
        {
            InitializeComponent();
        }

        public static int n = 0;

        //private void Iden()
        //{
        //    string sql = "SELECT setval('staff_id_staff_seq', max(employeeid)) from employees;";
        //    Main.Modification_Execute(sql);
        //}

        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Растения"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["Растения"].Rows[n]["name"].ToString();
            name_latin.Text = Main.ds.Tables["Растения"].Rows[n]["name_latin"].ToString();
            if (Main.ds.Tables["Растения"].Rows[n]["family_id"] != DBNull.Value)
            {
                string familyId = Main.ds.Tables["Растения"].Rows[n]["family_id"].ToString();
                family_id.SelectedValue = familyId;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["life_form_id"] != DBNull.Value)
            {
                string life_formid = Main.ds.Tables["Растения"].Rows[n]["life_form_id"].ToString();
                life_form_id.SelectedValue = life_formid;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["climotoforms_id"] != DBNull.Value)
            {
                string climotoformsId = Main.ds.Tables["Растения"].Rows[n]["climotoforms_id"].ToString();
                climotoforms_id.SelectedValue = climotoformsId;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["trophomorphs_id"] != DBNull.Value)
            {
                string trophomorphsId = Main.ds.Tables["Растения"].Rows[n]["trophomorphs_id"].ToString();
                trophomorphs_id.SelectedValue = trophomorphsId;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["geomorphs_id"] != DBNull.Value)
            {
                string geomorphsId = Main.ds.Tables["Растения"].Rows[n]["geomorphs_id"].ToString();
                geomorphs_id.SelectedValue = geomorphsId;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["biomorphs_id"] != DBNull.Value)
            {
                string biomorphsId = Main.ds.Tables["Растения"].Rows[n]["biomorphs_id"].ToString();
                biomorphs_id.SelectedValue = biomorphsId;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["hydromorphs_id"] != DBNull.Value)
            {
                string hydromorphsId = Main.ds.Tables["Растения"].Rows[n]["hydromorphs_id"].ToString();
                hydromorphs_id.SelectedValue = hydromorphsId;
            }
            if (Main.ds.Tables["Растения"].Rows[n]["zenomorphs_id"] != DBNull.Value)
            {
                string zenomorphsId = Main.ds.Tables["Растения"].Rows[n]["zenomorphs_id"].ToString();
                zenomorphs_id.SelectedValue = zenomorphsId;
            }
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            name.Text = "";
            name_latin.Text = "";


        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            Main.Table_Fill("Растения", "SELECT * FROM public.plants");
            if (Main.ds.Tables["Растения"].Rows.Count > n)
            {
                FieldForm_Fill();
            }

            Main.Table_Fill("Семейства", "Select * from families");

            if (Main.ds.Tables["Семейства"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            family_id.DataSource = Main.ds.Tables["Семейства"];
            family_id.DisplayMember = "name";
            family_id.ValueMember = "id";


            Main.Table_Fill("Трофоморфы", "Select * from trophomorphs");

            if (Main.ds.Tables["Трофоморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            trophomorphs_id.DataSource = Main.ds.Tables["Трофоморфы"];
            trophomorphs_id.DisplayMember = "name";
            trophomorphs_id.ValueMember = "id";

            Main.Table_Fill("Зеноморфы", "Select * from zenomorphs");

            if (Main.ds.Tables["Зеноморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            zenomorphs_id.DataSource = Main.ds.Tables["Зеноморфы"];
            zenomorphs_id.DisplayMember = "name";
            zenomorphs_id.ValueMember = "id";  
            
            Main.Table_Fill("ФормаЖизни", "Select * from life_forms");

            if (Main.ds.Tables["ФормаЖизни"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            life_form_id.DataSource = Main.ds.Tables["ФормаЖизни"];
            life_form_id.DisplayMember = "name";
            life_form_id.ValueMember = "id";   
            
            Main.Table_Fill("Гидроморфы", "Select * from hydromorphs");

            if (Main.ds.Tables["Гидроморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            hydromorphs_id.DataSource = Main.ds.Tables["Гидроморфы"];
            hydromorphs_id.DisplayMember = "name";
            hydromorphs_id.ValueMember = "id";


            Main.Table_Fill("Геоморфы", "Select * from geomorphs");

            if (Main.ds.Tables["Геоморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            geomorphs_id.DataSource = Main.ds.Tables["Геоморфы"];
            geomorphs_id.DisplayMember = "name";
            geomorphs_id.ValueMember = "id";

            Main.Table_Fill("Климотоморфы", "Select * from climotoforms");

            if (Main.ds.Tables["Климотоморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            climotoforms_id.DataSource = Main.ds.Tables["Климотоморфы"];
            climotoforms_id.DisplayMember = "name";
            climotoforms_id.ValueMember = "id";  
            
            Main.Table_Fill("Биоморфы", "Select * from biomorphs");

            if (Main.ds.Tables["Биоморфы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            biomorphs_id.DataSource = Main.ds.Tables["Биоморфы"];
            biomorphs_id.DisplayMember = "name";
            biomorphs_id.ValueMember = "id";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Растения"].Rows.Count) n++;
            if (Main.ds.Tables["Растения"].Rows.Count > n)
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
            n = Main.ds.Tables["Растения"].Rows.Count;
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
            if (Main.ds.Tables["Растения"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["Растения"].Rows.Count)
            {
                sql = "Update plants set name = '" + name.Text 
                    + "' , name_latin = '" + name_latin.Text
                    + "' , family_id = '" + family_id.SelectedValue.ToString()
                    + "' , life_form_id = '" + life_form_id.SelectedValue.ToString()
                    + "' , climotoforms_id = '" + climotoforms_id.SelectedValue.ToString()
                    + "' , trophomorphs_id = '" + trophomorphs_id.SelectedValue.ToString()
                    + "' , geomorphs_id = '" + geomorphs_id.SelectedValue.ToString()
                    + "' , biomorphs_id = '" + biomorphs_id.SelectedValue.ToString()
                    + "' , hydromorphs_id = '" + hydromorphs_id.SelectedValue.ToString()
                    + "' , zenomorphs_id = '" + zenomorphs_id.SelectedValue.ToString()
                    + "' where id= '" + id.Text+ "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("Растения", "SELECT * FROM public.plants");
                if (Main.ds.Tables["Растения"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
             
            }
            else
            {
                sql = "Insert into plants (id,name , name_latin, family_id, life_form_id, climotoforms_id, trophomorphs_id, geomorphs_id, biomorphs_id, hydromorphs_id,  zenomorphs_id ) " +
                    "values('" + Main.GenerateUid8() + "' , '" + name.Text + "' , '" + name_latin.Text 
                    + "' , '" + family_id.SelectedValue.ToString() 
                    + "' , '" + life_form_id.SelectedValue.ToString()
                    + "' , '" + climotoforms_id.SelectedValue.ToString()
                    + "' , '" + trophomorphs_id.SelectedValue.ToString()
                    + "' , '" + geomorphs_id.SelectedValue.ToString()
                    + "' , '" + biomorphs_id.SelectedValue.ToString()
                    + "' , '" + hydromorphs_id.SelectedValue.ToString()
                    + "' , '" + zenomorphs_id.SelectedValue.ToString() + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("Растения", "SELECT * FROM public.plants");
                if (Main.ds.Tables["Растения"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
             
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "Вы точно хотите удалить из справочника Растение с кодом " + id.Text + "?";
            string caption = "Удаление Растения";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from plants where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Растения"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Растения"].Rows.Count > n)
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
