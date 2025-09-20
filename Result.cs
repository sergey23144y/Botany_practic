using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Office.Interop.Excel;

namespace Botany
{
    public partial class Result : Form
    {
        public Result()
        {
            InitializeComponent();
        }


   
        private void FieldForm_Fill1()
        {
            var selectedObject = transetka1.SelectedItem;


            if (selectedObject != null)
            {
                // Если источником данных является DataTable, и вы хотите получить конкретное значение из выбранной строки
                if (selectedObject is DataRowView dataRowView)
                {
                    string valueToShow = dataRowView["count_types"].ToString();
                    count_types1.Text = valueToShow;
                    valueToShow = dataRowView["dominant"].ToString();
                    dominant1.Text = Main.load_plantName(valueToShow);
                    valueToShow = dataRowView["subdominant"].ToString();
                    subdominant1.Text = Main.load_plantName(valueToShow);
                }
              
            }
            else
            {
                MessageBox.Show("Нет выбранных строк.");
            }
        }

        private void FieldForm_Fill2()
        {
            var selectedObject = transetka2.SelectedItem;


            if (selectedObject != null)
            {
                // Если источником данных является DataTable, и вы хотите получить конкретное значение из выбранной строки
                if (selectedObject is DataRowView dataRowView)
                {
                    string valueToShow = dataRowView["count_types"].ToString();
                    count_types2.Text = valueToShow;
                    valueToShow = dataRowView["dominant"].ToString();
                    dominant2.Text = Main.load_plantName(valueToShow);
                    valueToShow = dataRowView["subdominant"].ToString();
                    subdominant2.Text = Main.load_plantName(valueToShow);

                }

            }
            else
            {
                MessageBox.Show("Нет выбранных строк.");
            }
        }

        private void FieldForm_Clear()
        {

        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {

            Main.Table_Fill("Трансетка1", "Select * from transetkas");
            Main.Table_Fill("Трансетка2", "Select * from transetkas");

            if (Main.ds.Tables["Трансетка1"].Rows.Count > 0 && Main.ds.Tables["Трансетка2"].Rows.Count > 0)
            {

                transetka1.DataSource = Main.ds.Tables["Трансетка1"];
                transetka1.DisplayMember = "name";
                transetka1.ValueMember = "id";

                FieldForm_Fill1();

                transetka2.DataSource = Main.ds.Tables["Трансетка2"];
                transetka2.DisplayMember = "name";
                transetka2.ValueMember = "id";

                FieldForm_Fill2();



            }
            
        }



        private void button7_Click(object sender, EventArgs e)
        {
            Main.tabControl1.Controls.Remove(Main.tabControl1.SelectedTab);
        }

        private void print_Click(object sender, EventArgs e)
        {
            Excel.Application Excel_ = new Excel.Application();
            Excel_.Visible = true;
            Excel.Workbook WorkBook_ = Excel_.Workbooks.Add();
            Excel.Worksheet Sheet_ = (Excel.Worksheet)WorkBook_.Sheets[1];

        

            string[] headers = { "Т1", "Т2" };
            string[] rowLabels = { "Кол вид", "Доминант", "Содоминант" };
            string[,] data = { { count_types1.Text, count_types2.Text }, };
            string[,] plantData = { { dominant1.Text, dominant2.Text }, {subdominant1.Text, subdominant2.Text } };

            // Заполняем заголовки
            for (int i = 0; i < headers.Length; i++)
            {
                Sheet_.Cells[1, i + 2] = headers[i];
            }

            // Заполняем данные
            for (int i = 0; i < rowLabels.Length; i++)
            {
                Sheet_.Cells[i + 2, 1] = rowLabels[i];

                for (int j = 0; j < data.GetLength(1); j++)
                {
                    Sheet_.Cells[i + 2, j + 2] = (i < data.GetLength(0)) ? data[i, j].ToString() : plantData[i - data.GetLength(0), j];

                }
            }
        

        Sheet_.Cells.Columns.EntireColumn.AutoFit();
        }

        private void transetka2_SelectedValueChanged(object sender, EventArgs e)
        {
            FieldForm_Fill2();
        }

        private void transetka1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FieldForm_Fill1();
        }
    }
}
