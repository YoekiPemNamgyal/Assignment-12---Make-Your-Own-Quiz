using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Assignment_12___Make_Your_Own_Quiz
{
    public partial class Que2Form : Form
    {
        public Que2Form()
        {
            InitializeComponent();
        }

        private void Que2Form_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                //Correct answer check
                if (radioButton1.Checked)
                {
                    ScoreManager.score++; 
                }

                Que3Form q3 = new Que3Form();
                q3.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }
    }
}
