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
    public partial class CreateRecordForm : Form
    {
        public CreateRecordForm()
        {
            InitializeComponent();
        }

        public string trialSiteId = "";

        private void CreateRecordForm_Load(object sender, EventArgs e)
        {
            Main.Table_Fill("Растения", "SELECT id, name FROM public.plants");

            plant.DataSource = Main.ds.Tables["Растения"];
            plant.DisplayMember = "name";
            plant.ValueMember = "id";
        }

        private void add_Click(object sender, EventArgs e)
        {
            string sql = "Insert into covered_plants (\"id\" , \"covered\", \"count\", \"plant_id\", \"trial_site_id\" , \"rating\") values('" + Main.GenerateUid8() + "' , '" + covered.Text + "' , '" 
                + count.Text + "' , '" + plant.SelectedValue.ToString() + "' , '" + trialSiteId + "' , '" + rating.Text + "')";
            if (!Main.Modification_Execute(sql))
                return;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
