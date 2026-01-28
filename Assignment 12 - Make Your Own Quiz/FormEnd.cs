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
    public partial class FormEnd : Form
    {
        public FormEnd()
        {
            InitializeComponent();
        }

        private void FormEnd_Load(object sender, EventArgs e)
        {
            //stop time
            ScoreManager.GameTimer.Stop();

            //show score
            lblScore.Text = $"Your Score: {ScoreManager.score}/5";

            //show time
            double seconds = ScoreManager.GameTimer.Elapsed.TotalSeconds;
            lblTime.Text = $"Total Time: {seconds:F1}seconds";
        }

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            TitleForm titleForm = new TitleForm();
            titleForm.Show();
            this.Hide();
        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }
    }
}
