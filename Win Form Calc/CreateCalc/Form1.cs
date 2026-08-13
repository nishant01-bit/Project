using System;
using System.Data;
namespace CreateCalc
{
    public partial class Application : Form
    {
        public Application()
        {
            InitializeComponent();
        }

        private void resultBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void AppendToCalculationString(object sender, EventArgs e)
        {
            Button invokedBtn = sender as Button;
            if (invokedBtn != null)
            {
                resultBox.Text += invokedBtn.Text;
            }
        }

        private void ClearEntry(object sender, EventArgs e)
        {
            resultBox.Text = string.Empty;
        }

        private void EvaluateCalculation(object sender, EventArgs e)
        {
            string expression = resultBox.Text;
            DataTable result = new DataTable();

            try
            {
                double evaluationResult =
                    Convert.ToDouble(result.Compute(expression, null));

                if (double.IsInfinity(evaluationResult) ||
                    double.IsNaN(evaluationResult))
                {
                    MessageBox.Show(
                        "Expression was evaluated to be undefined",
                        "Evaluation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    resultBox.Clear();
                    return;
                }

                resultBox.Text = evaluationResult.ToString();
            }
            catch (System.Data.SyntaxErrorException)
            {
                MessageBox.Show(
                    "Expression was not valid", "Syntax Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                resultBox.Clear();
            }
        }
    }
    }