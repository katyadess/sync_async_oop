using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;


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
                Stopwatch swSync = Stopwatch.StartNew();
                int result1 = Method1();
                int result2 = Method2();
                swSync.Stop();

                txtResults.Text = $"Synchronous Results:\r\nMethod1: {result1}\r\nMethod2: {result2}, Time={swSync.ElapsedMilliseconds} ms";

                RunAsyncMethods();

            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnRunAsync_Click(object sender, EventArgs e)
        {
            
        }

        private async void RunAsyncMethods()
        {
            try
            {
                Stopwatch swAsync = Stopwatch.StartNew();

                Task<int> task1 = Task.Run(() => Method1());
                Task<int> task2 = Task.Run(() => Method2());

                int[] results = await Task.WhenAll(task1, task2);

                swAsync.Stop();

                asyncResults.Text = $"Asynchronous Results:\r\nMethod1: {results[0]}\r\nMethod2: {results[1]}, Time={swAsync.ElapsedMilliseconds} ms";
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        private int Method1()
        {
            int sum = 0;
            for (int i = 1; i <= 10000000; i++)
            {
                sum *= i % 10;
                //sum += i % 10;
            }
            return sum;
        }

        private int Method2()
        {
            int product = 1;
            for (int i = 1; i <= 1000000000; i++)
            {
                product *= i % 5;
                //product += i % 5;
            }
            return product;
        }

    }

}
