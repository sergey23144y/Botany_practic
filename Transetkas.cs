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

namespace Botany
{
    public partial class Transetkas : Form
    {
        public Transetkas()
        {
            InitializeComponent();
        }

        public static int n = 0;

   
        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Трансетка"].Rows[n]["id"].ToString();
            geolocation.Text = Main.ds.Tables["Трансетка"].Rows[n]["geolocation"].ToString();
            square.Text = Main.ds.Tables["Трансетка"].Rows[n]["square"].ToString();
            at_create.Text = Main.ds.Tables["Трансетка"].Rows[n]["at_create"].ToString();
            name.Text= Main.ds.Tables["Трансетка"].Rows[n]["name"].ToString();
            count_types.Text = Main.ds.Tables["Трансетка"].Rows[n]["count_types"].ToString(); ;
            dominant.Text = Main.load_plantName(Main.ds.Tables["Трансетка"].Rows[n]["dominant"].ToString());
            subdominant.Text = Main.load_plantName(Main.ds.Tables["Трансетка"].Rows[n]["subdominant"].ToString());
            load_cover(id.Text);
            add.Enabled = true;
            delete.Enabled = true;
            id.Enabled = false;
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            geolocation.Text = "";
            square.Text = "";
            at_create.Text = "";
            name.Text = "";
            count_types.Text = "";
            dominant.Text = "";
            subdominant.Text = "";
            Main.ds.Tables["ПП"].Rows.Clear();
            covered_plant.DataSource = null;
            id.Enabled = false;
            add.Enabled = false;
            delete.Enabled = false;
            id.Focus();
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            Main.Table_Fill("Трансетка", "Select * from transetkas");


            if (Main.ds.Tables["Трансетка"].Rows.Count > n)
            {
                FieldForm_Fill();
            }



        }

        private void load_cover(string id)
        {
            if (Main.ds.Tables.Contains("ПП"))
            {
                Main.ds.Tables["ПП"].Clear();
            }

            string sql = "Select id, rating as \"Рейтинг\", count_types as \"Кол-во видов\", covered as \"Покрытие%\",dominant,subdominant from trial_sites where transetka_id = '" + this.id.Text + "';";
            Main.Table_Fill("ПП", sql);

            covered_plant.DataSource = Main.ds.Tables["ПП"].DefaultView;
            covered_plant.Columns["id"].Visible = false;
            covered_plant.Columns["dominant"].Visible = false;
            covered_plant.Columns["subdominant"].Visible = false;
            covered_plant.BackgroundColor = SystemColors.Control;
            covered_plant.RowHeadersVisible = false;
            covered_plant.AllowUserToAddRows = false;
            covered_plant.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            covered_plant.CurrentCell = null;

        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Трансетка"].Rows.Count) n++;
            if (Main.ds.Tables["Трансетка"].Rows.Count > n)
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
            n = Main.ds.Tables["Трансетка"].Rows.Count;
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
            if (Main.ds.Tables["Трансетка"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql;
            if (n < Main.ds.Tables["Трансетка"].Rows.Count)
            {
                sql = "Update transetkas set \"geolocation\" = '" + geolocation.Text + "' ,\"square\" = '" + square.Text + "' ,\"at_create\" = '" + at_create.Text + "' ,\"name\" = '" + name.Text + "' where id= '" + id.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.ds.Tables["Трансетка"].Rows[n].ItemArray = new object[] { id.Text, geolocation.Text, square.Text };
                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
            }
            else
            {
                sql = "Insert into transetkas (\"id\" , \"geolocation\", \"square\", \"at_create\", \"name\") values('" + Main.GenerateUid8() + "' , '" + geolocation.Text + "' , '" + square.Text + "' , '" + at_create.Text + "' , '" + name.Text + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                Main.ds.Tables["Трансетка"].Rows.Add(new object[] { id.Text, geolocation.Text });
                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
                Main.Table_Fill("Трансетка", "Select * from transetkas order by id");


                if (Main.ds.Tables["Трансетка"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string sql = "";
            string message = "Вы точно хотите удалить из справочника квалификацию с кодом " + id.Text + "?";
            string caption = "Удаление абонемента";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }


            foreach (DataGridViewRow row in covered_plant.Rows)
            {

                sql = "Delete from covered_plants where trial_site_id = '" + row.Cells["id"].Value.ToString() + "';";

                Main.Modification_Execute(sql);


                sql = "Delete from trial_sites where id='" + row.Cells["id"].Value.ToString() + "'";

                Main.Modification_Execute(sql);

            }

             sql = "Delete from transetkas where id='" + id.Text + "'";

            Main.Modification_Execute(sql);

            Main.ds.Tables["Трансетка"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Трансетка"].Rows.Count > n)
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
            PlaceCreate createRecordForm = new PlaceCreate();
            createRecordForm.transetka_id = Main.ds.Tables["Трансетка"].Rows[n]["id"].ToString();

            createRecordForm.ShowDialog();
            
            FieldForm_Fill();
            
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



                    string sql = "Delete from covered_plants where trial_site_id = '" + row.Cells["id"].Value.ToString() + "';";

                    Main.Modification_Execute(sql);


                    sql = "Delete from trial_sites where id='" + row.Cells["id"].Value.ToString() + "'";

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

        private void covered_plant_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < covered_plant.Rows.Count)
            {
       
                PlaceCreate createRecordForm = new PlaceCreate();
                createRecordForm.transetka_id = Main.ds.Tables["Трансетка"].Rows[n]["id"].ToString();
                createRecordForm.idPlace = covered_plant.Rows[e.RowIndex].Cells["id"].Value.ToString();
            if (createRecordForm.ShowDialog() == DialogResult.OK)
                {
                    FieldForm_Fill();
                }
            }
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

            HashSet<string> uniquePlantIds = new HashSet<string>();


            if (Main.ds.Tables["ПП"].Rows.Count != 0)
            {
                for (int i = 0; i < Main.ds.Tables["ПП"].Rows.Count; i++)
                {
                    string trialSiteId = Main.ds.Tables["ПП"].Rows[i]["id"].ToString();

                    // Запрос для выбора уникальных plant_id для конкретного trial_site_id
                    string sql1 = $"SELECT DISTINCT plant_id FROM covered_plants WHERE trial_site_id = '{trialSiteId}'";

                    // Заполняем DataTable с уникальными plant_id
                    Main.Table_Fill("Unique_PlantIds", sql1);

                    foreach (DataRow row in Main.ds.Tables["Unique_PlantIds"].Rows)
                    {
                        string plantId = row["plant_id"].ToString();
                        uniquePlantIds.Add(plantId);
                    }

                    Main.ds.Tables["Unique_PlantIds"].Clear();

                 



                }

                var mostFrequentDominant = Main.ds.Tables["ПП"].AsEnumerable()
                 .GroupBy(row => row.Field<string>("dominant"))
                 .OrderByDescending(group => group.Count())
                 .Select(group => new
                 {
                     Value = group.Key,
                     Frequency = group.Count()
                 })
                 .FirstOrDefault();


                // Наиболее часто встречающееся значение в поле subdominant
                var mostFrequentSubdominant = Main.ds.Tables["ПП"].AsEnumerable()
                    .GroupBy(row => row.Field<string>("subdominant"))
                    .OrderByDescending(group => group.Count())
                    .Select(group => new
                    {
                        Value = group.Key,
                        Frequency = group.Count()
                    })
                    .FirstOrDefault();

                if(mostFrequentSubdominant.Value == mostFrequentDominant.Value)
                {
                    var mostFrequentSubdominantDuble = Main.ds.Tables["ПП"].AsEnumerable()
                 .GroupBy(row => row.Field<string>("subdominant"))
                 .OrderByDescending(group => group.Count())
                 .Where(group => group.Count() < mostFrequentSubdominant.Frequency)
                 .Select(group => new
                 {
                     Value = group.Key,
                     Frequency = group.Count()
                 })
                 .FirstOrDefault();
                }

         


                string sql = "Update transetkas set \"count_types\" = '" + uniquePlantIds.Count.ToString() +
                "', \"dominant\" = '" + mostFrequentDominant.Value +
                "', \"subdominant\" = '" + mostFrequentSubdominant.Value +
                "' where id= '" + id.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;
                string sql2 = "Select id, rating as \"Рейтинг\", count_types as \"Кол-во видов\", covered as \"Покрытие%\",dominant,subdominant from trial_sites where transetka_id = '" + this.id.Text + "';";
                Main.Table_Fill("ПП", sql);


                if (Main.ds.Tables["ПП"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }


            }
            else
            {
                MessageBox.Show("Нет ПП для анализа.");
                return;
            }
        }
    }
}
