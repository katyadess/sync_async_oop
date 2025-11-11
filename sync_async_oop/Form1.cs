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
            double sum = 0;
            for (int i = 1; i <= 50000000; i++)
            {
                sum += Math.Sqrt(i % 10) + Math.Sin(i % 5);
            }
            return (int)sum;
        }

        private int Method2()
        {
            double product = 1;
            for (int i = 1; i <= 20000000; i++)
            {
                product *= 1 + (i % 5) * 0.01; 
            }
            return (int)product;
        }

    }

}
