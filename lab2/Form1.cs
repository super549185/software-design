using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int RecursiveFactorial(int n)
        {
            if (n == 0) return 1;

            return n + RecursiveFactorial(n - 1);
        }

        private void btnCalculateFactorial_Click_1(object sender, EventArgs e)
        {
            int n = int.Parse(txtInput.Text);
            int result = RecursiveFactorial(n);
            lblResult.Text = $"Factorial: {result}";


        }

        public int RecursiveSum(int[] numbers, int n)
        {
            if (n == 0) return numbers[0];
            return numbers[n - 1] + RecursiveSum(numbers, n - 1);
        }

        private void btnCalculateSum_Click_1(object sender, EventArgs e)
        {
            int[] numbers = txtArrayInput.Text.Split(',').Select(int.Parse).ToArray();
            int result = RecursiveSum(numbers, numbers.Length - 1);
            lblSumResult.Text = $"Sum: {result}";
        }

   

      
    }
}
