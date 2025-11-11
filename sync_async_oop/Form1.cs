using System;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace sync_async_oop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRunSync_Click(object sender, EventArgs e)
        {
            try
            {
                int result1 = Method1();
                int result2 = Method2();

                txtResults.Text = $"Synchronous Results:\r\nMethod1: {result1}\r\nMethod2: {result2}";
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async Task btnRunAsync_Click(object sender, EventArgs e)
        {
            try
            {
                Task<int> task1 = Task.Run(() => Method1());
                Task<int> task2 = Task.Run(() => Method2());
                
                int result1 = await task1;
                int result2 = await task2;

                txtResults.Text = $"Asynchronous Results:\r\nMethod1: {result1}\r\nMethod2: {result2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        private int Method1()
        {
            int sum = 0;
            for (int i = 1; i <= 100; i++)
            {
                sum += i;
                Task.Delay(10).Wait(); // Simulate work 
            }
            return sum;
        }

        private int Method2()
        {
            int product = 1;
            for (int i = 1; i <= 10; i++)
            {
                product *= i;
                Task.Delay(20).Wait(); // Simulate work 
            }
            return product;
        }

    }

}
