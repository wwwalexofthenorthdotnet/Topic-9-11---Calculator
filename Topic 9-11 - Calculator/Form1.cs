using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_9_11___Calculator
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
        }
        private void btnOne_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "1";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "1";
            }
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "2";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "2";
            }
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "3";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "3";
            }
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "4";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "4";
            }
        }

        private void btnFive_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "5";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "5";
            }
        }

        private void btnSix_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "6";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "6";
            }
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "7";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "7";
            }
        }

        private void btnEight_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "8";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "8";
            }
        }

        private void btnNine_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "9";
            else
            {

                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "9";
            }
        }
        private void btnZero_Click(object sender, EventArgs e)
        {
            if (lblValue1.Text == "?")
                lblValue1.Text = "0";
            else
            {
                
                if (lblOperator.Text == "Sqrt")
                    lblValue2.Text = "?";
                else
                    lblValue2.Text = "0";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "+";
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "-";
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "*";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "/";

        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "Sqrt";
            lblValue2.Text = "?";
        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "^";
        }

        private void btnAvg_Click(object sender, EventArgs e)
        {
            lblOperator.Text = "Average";
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (lblOperator.Text == "?")
                lblOutput.Text = "= invalid";
            else if (lblValue1.Text == "?")
                lblOutput.Text = "= invalid";
            else if (lblValue2.Text == "?" && lblOperator.Text != "Sqrt")
                lblOutput.Text = "= invalid";
            else if (lblOperator.Text == "+")
            {
                lblOutput.Text == "= " +;
            }

        }
    }
}
