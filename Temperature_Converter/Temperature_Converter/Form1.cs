using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temperature_Converter
{
    public partial class frmTemperature : Form
    {

        int TempF, TempC;
        public frmTemperature()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void vsbTemp_Scroll(object sender, ScrollEventArgs e)
        {
            TempF = vsbTemp.Value;
            lblTempF.Text = Convert.ToString(TempF);
            TempC = Convert.ToInt32((TempF - 32) * 5 / 9);
            lblTempC.Text = Convert.ToString(TempC);
        }

        private void lblTempC_Click(object sender, EventArgs e)
        {
            TempF = vsbTemp.Value;
            lblTempF.Text = Convert.ToString(TempF);
            TempC = Convert.ToInt32((TempF - 32) * 5 / 9);
            lblTempC.Text = Convert.ToString(TempC);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult iExit;
            iExit = MessageBox.Show("Confirm if you want to exit", "Temperature Conversion", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (iExit == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
