using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_12___Make_Your_Own_Quiz
{
    public partial class Que5Form : Form
    {
        public Que5Form()
        {
            InitializeComponent();
        }

        private void Que5Form_Load(object sender, EventArgs e)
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

                FormEnd formEnd = new FormEnd();
                formEnd.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }
    }
}
