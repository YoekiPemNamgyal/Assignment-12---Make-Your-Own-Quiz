using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_12___Make_Your_Own_Quiz
{
    public partial class Que1Form : Form
    {
        public Que1Form()
        {
            InitializeComponent();
        }

        private void Que1Form_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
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

                Que2Form q2 = new Que2Form();
                q2.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }
    }
}
