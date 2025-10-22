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
            lblOperator.Text = "X";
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
            double value1, value2;

            double.TryParse(lblValue1.Text, out value1);
            double.TryParse(lblValue2.Text, out value2);

            lblInstructions.Text = "Press C to continue.";

            btnAdd.Enabled = false;
            btnSubtract.Enabled = false;
            btnDivide.Enabled = false;
            btnMultiply.Enabled = false;
            btnSqrt.Enabled = false;
            btnPow.Enabled = false;
            btnAvg.Enabled = false;
            btnOne.Enabled = false;
            btnTwo.Enabled = false;
            btnThree.Enabled = false;
            btnFour.Enabled = false;
            btnFive.Enabled = false;
            btnSix.Enabled = false;
            btnSeven.Enabled = false;
            btnEight.Enabled = false;
            btnNine.Enabled = false;
            btnZero.Enabled = false;

            if (lblOperator.Text == "?")
                lblOutput.Text = "= invalid";
            else if (lblValue1.Text == "?")
                lblOutput.Text = "= invalid";
            else if (lblValue2.Text == "?" && lblOperator.Text != "Sqrt")
                lblOutput.Text = "= invalid";
            else if (lblOperator.Text == "+")
            {
                lblOutput.Text = "= " + (value1 + value2);
            }
            else if (lblOperator.Text == "-")
            {
                lblOutput.Text = "= " + (value1 - value2);
            }
            else if (lblOperator.Text == "/")
            {
                lblOutput.Text = "= " + (value1 / value2);
            }
            else if (lblOperator.Text == "X")
            {
                lblOutput.Text = "= " + (value1 * value2);
            }
            else if (lblOperator.Text == "Sqrt")
            {
                lblOutput.Text = "= " + (Math.Sqrt(value1));
            }

            else if (lblOperator.Text == "^")
            {
                lblOutput.Text = "= " + (Math.Pow(value1, value2));
            }

            else if (lblOperator.Text == "^")
            {
                lblOutput.Text = "= " + (Math.Pow(value1, value2));
            }

            else if (lblOperator.Text == "Average")
            {
                lblOutput.Text = "= " + ((value1 + value2) / 2);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lblValue1.Text = "?";
            lblValue2.Text = "?";
            lblOperator.Text = "?";
            lblOutput.Text = "= ?";

            lblInstructions.Text = "Select 1 or 2 numbers and select an operator";

            btnAdd.Enabled = true;
            btnSubtract.Enabled = true;
            btnDivide.Enabled = true;
            btnMultiply.Enabled = true;
            btnSqrt.Enabled = true;
            btnPow.Enabled = true;
            btnAvg.Enabled = true;
            btnOne.Enabled = true;
            btnTwo.Enabled = true;
            btnThree.Enabled = true;
            btnFour.Enabled = true;
            btnFive.Enabled = true;
            btnSix.Enabled = true;
            btnSeven.Enabled = true;
            btnEight.Enabled = true;
            btnNine.Enabled = true;
            btnZero.Enabled = true;
        }
    }
}
