using Microsoft.Office.Interop.Excel;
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
    public partial class PlaceCreate : Form
    {
        public PlaceCreate()
        {
            InitializeComponent();
        }

        public string transetka_id = "";
        public string idPlace = "";

   
        private void FieldForm_Fill()
        {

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
            id.Enabled = false;
            add.Enabled = false;
            delete.Enabled = false;
            id.Focus();
        }

        private void load_cover(string id)
        {
            if (Main.ds.Tables.Contains("Покрытие"))
            {
                Main.ds.Tables["Покрытие"].Clear();
            }

            string sql = "SELECT cp.id, cp.covered as \"Покрытие %\", cp.count as \"Кол-во\", pl.name as \"Растения\", cp.rating as \"Рейтинг\" " +
                "FROM public.covered_plants cp JOIN public.plants pl ON cp.plant_id = pl.id WHERE trial_site_id = '" + id + "';";
            Main.Table_Fill("Покрытие", sql);

            covered_plant.DataSource = Main.ds.Tables["Покрытие"].DefaultView;
            covered_plant.Columns["id"].Visible = false;
            covered_plant.BackgroundColor = SystemColors.Control;
            covered_plant.RowHeadersVisible = false;
            covered_plant.AllowUserToAddRows = false;
            covered_plant.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            covered_plant.CurrentCell = null;

        }




        private void button10_Click(object sender, EventArgs e)
        {
            string sql;
            if(idPlace == null || idPlace == "")
            {
                string idTrialSites = Main.GenerateUid8();
                sql = "Insert into trial_sites (\"id\" , \"square\", \"covered\" , \"transetka_id\",  \"rating\") values('" + idTrialSites + "' , '" + square.Text + "' , '" + covered.Text + "' , '" + transetka_id + "' , '" + rating.Text + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);

                Main.Table_Fill("Пробная", "Select * from trial_sites WHERE id = '" + idPlace + "'; ");

                id.Text = idTrialSites;

                FieldForm_Fill();

                label1.Visible = false;
            }
            else
            {
                sql = "Update trial_sites set \"square\" = '" + square.Text + "' ,\"covered\" = '" + covered.Text + "' ,\"rating\" = '" + rating.Text + "' where id= '" + id.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;

                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);

                Main.Table_Fill("Пробная", "Select * from trial_sites WHERE id = '" + idPlace + "'; ");
            }
         
        }

        private void PlaceCreate_Load(object sender, EventArgs e)
        {


            if(idPlace == null || idPlace == "")
            {
                FieldForm_Clear();
            }
            else
            {
                Main.Table_Fill("Пробная", "Select * from trial_sites WHERE id = '" + idPlace + "'; ");

                id.Text = Main.ds.Tables["Пробная"].Rows[0]["id"].ToString();
                covered.Text = Main.ds.Tables["Пробная"].Rows[0]["covered"].ToString();
                square.Text = Main.ds.Tables["Пробная"].Rows[0]["square"].ToString();
                rating.Text = Main.ds.Tables["Пробная"].Rows[0]["rating"].ToString();
                count_types.Text = Main.ds.Tables["Пробная"].Rows[0]["count_types"].ToString();
                dominant.Text = Main.load_plantName(Main.ds.Tables["Пробная"].Rows[0]["dominant"].ToString());
                subdominant.Text = Main.load_plantName(Main.ds.Tables["Пробная"].Rows[0]["subdominant"].ToString());
                label1.Visible = false;

                FieldForm_Fill();
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void add_Click(object sender, EventArgs e)
        {
            CreateRecordForm createRecordForm = new CreateRecordForm();
            createRecordForm.trialSiteId = id.Text;

            if (createRecordForm.ShowDialog() == DialogResult.OK)
            {
                FieldForm_Fill();
            }
        }

        private void delete_Click(object sender, EventArgs e)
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

        private void button8_Click(object sender, EventArgs e)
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

            string sql1 = "SELECT COUNT(*) as record_count FROM covered_plants WHERE trial_site_id = '" + id.Text + "';";
            Main.Table_Fill("Количество", sql1);
            string count = Main.ds.Tables["Количество"].Rows[0]["record_count"].ToString();
            if (count != "0")
            {
                string sql2 = "SELECT cp.*, p.name AS plant_name " +
                           "FROM covered_plants cp " +
                           "JOIN plants p ON cp.plant_id = p.id " +
                           "WHERE cp.trial_site_id = '" + id.Text + "' " +
                           "ORDER BY cp.covered DESC " +
                           "LIMIT 1;";
                Main.Table_Fill("Доминанта", sql2);
                string sql3 = "SELECT cp.*, p.name AS plant_name " +
                                "FROM covered_plants cp " +
                                "JOIN plants p ON cp.plant_id = p.id " +
                                "WHERE cp.trial_site_id = '" + id.Text + "' " +
                                "ORDER BY cp.covered DESC " +
                                "OFFSET 1 " +
                                "LIMIT 1; ";
                Main.Table_Fill("Содоминанта", sql3);


                string dominantText = Main.ds.Tables["Доминанта"].Rows[0]["plant_id"].ToString();

                string sql = "";
                if (Main.ds.Tables["Содоминанта"].Rows.Count > 0)
                {
                    sql = "Update trial_sites set \"count_types\" = '" + count +
                  "', \"dominant\" = '" + dominantText +
                  "', \"subdominant\" = '" + Main.ds.Tables["Содоминанта"].Rows[0]["plant_id"].ToString() +
                  "' where id= '" + id.Text + "';";
                }
                else
                {
                    sql = "Update trial_sites set \"count_types\" = '" + count +
                        "', \"dominant\" = '" + dominantText +
                        "' where id= '" + id.Text + "';";
                }

                if (!Main.Modification_Execute(sql))
                    return;


                Main.Table_Fill("Пробная", "Select * from trial_sites order by id");


                if (Main.ds.Tables["Пробная"].Rows.Count > 0)
                {
                    FieldForm_Fill();
                }

                count_types.Text = Main.ds.Tables["Пробная"].Rows[0]["count_types"].ToString();
                dominant.Text = Main.load_plantName(Main.ds.Tables["Пробная"].Rows[0]["dominant"].ToString());
                subdominant.Text = Main.load_plantName(Main.ds.Tables["Пробная"].Rows[0]["subdominant"].ToString());
            }
            else
            {
                MessageBox.Show("Нет видов для анализа.");
                return;
            }
        }
    }
}
