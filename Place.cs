using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Botany
{
    public partial class Place : Form
    {
        public Place()
        {
            InitializeComponent();
        }

        public static int n = 0;

   
        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["ПП"].Rows[n]["id"].ToString();
            square.Text = Main.ds.Tables["ПП"].Rows[n]["square"].ToString();
            covered.Text = Main.ds.Tables["ПП"].Rows[n]["covered"].ToString();
            rating.Text = Main.ds.Tables["ПП"].Rows[n]["rating"].ToString();
            count_types.Text = Main.ds.Tables["ПП"].Rows[n]["count_types"].ToString();
            dominant.Text = Main.load_plantName(Main.ds.Tables["ПП"].Rows[n]["dominant"].ToString());
            subdominant.Text = Main.load_plantName(Main.ds.Tables["ПП"].Rows[n]["subdominant"].ToString());
            if (Main.ds.Tables["ПП"].Rows[n]["transetka_id"] != DBNull.Value)
            {
                string transetId = Main.ds.Tables["ПП"].Rows[n]["transetka_id"].ToString();
                transetka.SelectedValue = transetId;
            }
            load_cover(id.Text);
            add.Enabled = true;
            delete.Enabled = true;
            id.Enabled = false;
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            square.Text = "";
            covered.Text = "";
            rating.Text = "";
            Main.ds.Tables["Покрытие"].Rows.Clear();
            covered_plant.DataSource = null;
            id.Enabled = false;
            add.Enabled = false;
            delete.Enabled = false;
            id.Focus();
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            Main.Table_Fill("ПП", "Select * from trial_sites order by id");


            if (Main.ds.Tables["ПП"].Rows.Count > n)
            {
                FieldForm_Fill();
            }


            Main.Table_Fill("Покрытие", "SELECT cp.covered as \"Покрытие %\", cp.count as \"Кол-во\", pl.name as \"Растения\",  cp.rating as \"Рейтинг\" " +
                "FROM public.covered_plants cp JOIN public.plants pl ON cp.plant_id = pl.id;");

            if (Main.ds.Tables["Покрытие"].Rows.Count > n)
            {
                FieldForm_Fill();
            }

            covered_plant.DataSource = Main.ds.Tables["Покрытие"].DefaultView;
            covered_plant.BackgroundColor = SystemColors.Control;
            covered_plant.RowHeadersVisible = false;
            covered_plant.AllowUserToAddRows = false;
            covered_plant.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            covered_plant.CurrentCell = null;
            covered_plant.ScrollBars = ScrollBars.Horizontal;

            Main.Table_Fill("Трансетка", "Select * from transetkas");

            if (Main.ds.Tables["Трансетка"].Rows.Count > n)
            {
             
                transetka.DataSource = Main.ds.Tables["Трансетка"];
                transetka.DisplayMember = "name";
                transetka.ValueMember = "id";

                FieldForm_Fill();
            }
       

        }


        private void load_cover(string id)
        {
            if (Main.ds.Tables.Contains("Покрытие"))
            {
                Main.ds.Tables["Покрытие"].Clear();
            }

            string sql = "SELECT cp.id, cp.covered as \"Покрытие %\", cp.count as \"Кол-во\", pl.name as \"Растения\",  cp.rating as \"Рейтинг\" " +
                "FROM public.covered_plants cp JOIN public.plants pl ON cp.plant_id = pl.id WHERE trial_site_id = '" + id + "';";
            Main.Table_Fill("Покрытие", sql);

            covered_plant.DataSource = Main.ds.Tables["Покрытие"].DefaultView;
            covered_plant.Columns["id"].Visible = false;
            covered_plant.BackgroundColor = SystemColors.Control;
            covered_plant.RowHeadersVisible = false;
            covered_plant.AllowUserToAddRows = false;
            covered_plant.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            covered_plant.CurrentCell = null;
            covered_plant.ScrollBars = ScrollBars.Horizontal;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["ПП"].Rows.Count) n++;
            if (Main.ds.Tables["ПП"].Rows.Count > n)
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
            n = Main.ds.Tables["ПП"].Rows.Count;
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
            if (Main.ds.Tables["ПП"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql;
            if (n < Main.ds.Tables["ПП"].Rows.Count)
            {
                sql = "Update trial_sites set \"square\" = '" + square.Text + "' ,\"covered\" = '" + covered.Text + "' ,\"rating\" = '" + rating.Text + "' ,\"transetka_id\" = '" + transetka.SelectedValue.ToString() + "' where id= '" + id.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("ПП", "Select * from trial_sites order by id");


                if (Main.ds.Tables["ПП"].Rows.Count > n)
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
                sql = "Insert into trial_sites (\"id\" , \"square\", \"covered\" , \"transetka_id\",  \"rating\") values('" + Main.GenerateUid8() + "' , '" + square.Text + "' , '" + covered.Text + "' , '" + transetka.SelectedValue.ToString() + "' , '" + rating.Text + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
                Main.Table_Fill("ПП", "Select * from trial_sites order by id");


                if (Main.ds.Tables["ПП"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "Вы точно хотите удалить из справочника квалификацию с кодом " + id.Text + "?";
            string caption = "Удаление абонемента";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }


            string sql = "Delete from covered_plants where trial_site_id = '" + id.Text + "';";

            Main.Modification_Execute(sql);


            sql =  "Delete from trial_sites where id='" + id.Text + "'";

            Main.Modification_Execute(sql);

            Main.ds.Tables["ПП"].Rows.RemoveAt(n);

            if (Main.ds.Tables["ПП"].Rows.Count > n)
                FieldForm_Fill();
            else
                FieldForm_Clear();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Main.tabControl1.Controls.Remove(Main.tabControl1.SelectedTab);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            CreateRecordForm createRecordForm = new CreateRecordForm();
            createRecordForm.trialSiteId = Main.ds.Tables["ПП"].Rows[n]["id"].ToString();

            if (createRecordForm.ShowDialog() == DialogResult.OK)
            {
                FieldForm_Fill();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (covered_plant.SelectedRows.Count > 0)
            {

                string message = "Вы точно хотите удалить из справочника растений ?";
                string caption = "Удаление абонемента";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, caption, buttons);
                if (result == DialogResult.No) { return; }

                foreach (DataGridViewRow row in covered_plant.SelectedRows)
                {
             

                    string sql = "Delete from covered_plants where id = '" + row.Cells["id"].Value.ToString() + "';";

                    Main.Modification_Execute(sql);


                }
            }
            else
            {
                MessageBox.Show("Нет выбранных строк.");
                return;
            }

            FieldForm_Fill();




        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            if (Main.ds.Tables.Contains("Количество"))
            {
                Main.ds.Tables["Количество"].Clear();
            }
            if (Main.ds.Tables.Contains("Доминанта"))
            {
                Main.ds.Tables["Доминанта"].Clear();
            }
            if (Main.ds.Tables.Contains("Содоминанта"))
            {
                Main.ds.Tables["Содоминанта"].Clear();
            }

            string sql1 = "SELECT COUNT(*) as record_count FROM covered_plants WHERE trial_site_id = '" + Main.ds.Tables["ПП"].Rows[n]["id"].ToString() + "';";
            Main.Table_Fill("Количество", sql1);
            string count = Main.ds.Tables["Количество"].Rows[0]["record_count"].ToString();
            if (count != "0")
            {
                string sql2 = "SELECT cp.*, p.name AS plant_name " +
                           "FROM covered_plants cp " +
                           "JOIN plants p ON cp.plant_id = p.id " +
                           "WHERE cp.trial_site_id = '" + Main.ds.Tables["ПП"].Rows[n]["id"].ToString() + "' " +
                           "ORDER BY cp.covered DESC " +
                           "LIMIT 1;";
                Main.Table_Fill("Доминанта", sql2);
                string sql3 = "SELECT cp.*, p.name AS plant_name " +
                                "FROM covered_plants cp " +
                                "JOIN plants p ON cp.plant_id = p.id " +
                                "WHERE cp.trial_site_id = '" + Main.ds.Tables["ПП"].Rows[n]["id"].ToString() + "' " +
                                "ORDER BY cp.covered DESC " +
                                "OFFSET 1 " +
                                "LIMIT 1; ";
                Main.Table_Fill("Содоминанта", sql3);



                string dominant = Main.ds.Tables["Доминанта"].Rows[0]["plant_id"].ToString();
          
                string sql = "";
                if (Main.ds.Tables["Содоминанта"].Rows.Count > 0)
                {
                    sql = "Update trial_sites set \"count_types\" = '" + count +
                  "', \"dominant\" = '" + dominant +
                  "', \"subdominant\" = '" + Main.ds.Tables["Содоминанта"].Rows[0]["plant_id"].ToString() +
                  "' where id= '" + id.Text + "';";
                }
                else
                {
                    sql = "Update trial_sites set \"count_types\" = '" + count +
                        "', \"dominant\" = '" + dominant +
                        "' where id= '" + id.Text + "';";
                }
       
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("ПП", "Select * from trial_sites order by id");


                if (Main.ds.Tables["ПП"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
            }
            else
            {
                MessageBox.Show("Нет видов для анализа.");
                return;
            }
        }
    }
}
