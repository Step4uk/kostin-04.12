using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using kostin_04._12.model_EF;

namespace kostin_04._12
 
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Model1 database = new Model1();

        List<Pavilion> pavilions = new List<Pavilion>();

        List<Pavilion> pavilionsChange = new List<Pavilion>();

        List<string> pavilionsProp = new List<string>();


        private void loadStartData()
        {
            pavilionBindingSource.DataSource = pavilionsChange;
        }
        private void LoadDataCombo()
        {
            pavilionsProp = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();

            pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);

            comboBox1.DataSource = pavilionsProp;

            comboBox1.SelectedIndex = 0;
        }
        private void LoadOrder()
        {
            pavilionsChange = checkBox1.Checked ?
            pavilionsChange.OrderByDescending(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList()
            : pavilionsChange.OrderBy(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList();
            loadStartData();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            pavilionsChange = pavilions = database.Pavilion.ToList();

            loadStartData();
            LoadDataCombo();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            pavilionsChange = pavilions.Where(x => x.Status.Contains(textBox1.Text)).ToList();
            LoadOrder();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }
    }
}
