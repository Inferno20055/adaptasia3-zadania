using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace adaptasia3_zadania
{
    public partial class Form1 : Form
    {
        private Thread threadNumbers;
        private Thread threadLetters;
        private Thread threadSymbols;

        // Индексы для хранения данных
        private BindingList<string> dataList = new BindingList<string>();

        private string sourceFilePath = "";
        private string destinationFolderPath = "";
        private int threadCount = 1;

        private long totalBytes = 0;
        private long totalCopiedBytes = 0;
        private object lockObject = new object();
        private CancellationTokenSource cts;
        private ManualResetEventSlim pauseEvent = new ManualResetEventSlim(true);
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = dataList;

        }

        private void potok1_Click(object sender, EventArgs e)
        {
            if (threadNumbers == null || !threadNumbers.IsAlive)
            {
                threadNumbers = new Thread(() => GenerateNumbers());
                threadNumbers.IsBackground = true;
                threadNumbers.Start();
            }
        }

        private void potok2_Click(object sender, EventArgs e)
        {
            if (threadLetters == null || !threadLetters.IsAlive)
            {
                threadLetters = new Thread(() => GenerateLetters());
                threadLetters.IsBackground = true;
                threadLetters.Start();
            }
        }
        private void potoc3_Click(object sender, EventArgs e)
        {
            if (threadSymbols == null || !threadSymbols.IsAlive)
            {
                threadSymbols = new Thread(() => GenerateSymbols());
                threadSymbols.IsBackground = true;
                threadSymbols.Start();
            }
        }

        private void GenerateNumbers()
        {
            Random rnd = new Random();
            while (true)
            {
                int num = rnd.Next(0, 100);
                AddData($"Number: {num}");
                Thread.Sleep(500);
            }
        }

        private void GenerateLetters()
        {
            Random rnd = new Random();
            while (true)
            {
                char c = (char)rnd.Next('A', 'Z' + 1);
                AddData($"Letter: {c}");
                Thread.Sleep(500);
            }
        }

        private void GenerateSymbols()
        {
            Random rnd = new Random();
            char[] symbols = { '!', '@', '#', '$', '%', '&' };
            while (true)
            {
                char c = symbols[rnd.Next(symbols.Length)];
                AddData($"Symbol: {c}");
                Thread.Sleep(500);
            }
        }

        // Метод добавления данных
        private void AddData(string data)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    if (dataList.Count >= 50)
                    {
                        dataList.RemoveAt(0);
                    }
                    dataList.Add(data);
                    listBoxResults.Items.Add(data);
                    if (listBoxResults.Items.Count > 50)
                        listBoxResults.Items.RemoveAt(0);
                }));
            }
            else
            {
                if (dataList.Count >= 50)
                {
                    dataList.RemoveAt(0);
                }
                dataList.Add(data);
                listBoxResults.Items.Add(data);
                if (listBoxResults.Items.Count > 50)
                    listBoxResults.Items.RemoveAt(0);
            }
        }

        

        private void pagepotoc1_Click(object sender, EventArgs e)
        {
            if (threadNumbers != null && threadNumbers.IsAlive)
            {
                threadNumbers.Priority = ThreadPriority.AboveNormal;
            }
        }

        private void dawnpotoc1_Click(object sender, EventArgs e)
        {
            if (threadNumbers != null && threadNumbers.IsAlive)
            {
                threadNumbers.Priority = ThreadPriority.BelowNormal;
            }
        }

        private void dawnpotoc2_Click(object sender, EventArgs e)
        {
            if (threadLetters != null && threadLetters.IsAlive)
            {
                threadLetters.Priority = ThreadPriority.BelowNormal;
            }
        }

        private void pagepotoc2_Click(object sender, EventArgs e)
        {
            if (threadLetters != null && threadLetters.IsAlive)
            {
                threadLetters.Priority = ThreadPriority.AboveNormal;
            }
        }

        private void dawnpotoc3_Click(object sender, EventArgs e)
        {
            if (threadSymbols != null && threadSymbols.IsAlive)
            {
                threadSymbols.Priority = ThreadPriority.BelowNormal;
            }

        }
        private void pagepotok3_Click(object sender, EventArgs e)
        {
            if (threadSymbols != null && threadSymbols.IsAlive)
            {
                threadSymbols.Priority = ThreadPriority.AboveNormal;
            }

        }

        private void browseSourceButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                sourceFilePath = ofd.FileName;
                sourceFileTextBox.Text = sourceFilePath;
            }
        }

        private void browseDestButton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                destinationFolderPath = fbd.SelectedPath;
                destFolderTextBox.Text = destinationFolderPath;
            }
        }

        private async  void startButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(sourceFilePath) || string.IsNullOrEmpty(destinationFolderPath))
            {
                MessageBox.Show("Выберите исходный файл и папку назначения.");
                return;
            }
            cts = new CancellationTokenSource();
            pauseEvent.Set();
            threadCount = (int)threadCountNumericUpDown.Value;

            string destinationFilePath = Path.Combine(destinationFolderPath, Path.GetFileName(sourceFilePath));


            FileInfo fi = new FileInfo(sourceFilePath);
            totalBytes = fi.Length;
            totalCopiedBytes = 0;
            progressBar.Value = 0;


            using (FileStream sourceStream = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read))
            {
                using (FileStream destStream = new FileStream(destinationFilePath, FileMode.Create, FileAccess.Write))
                {
                    await CopyFileAsync(sourceStream, destStream, totalBytes, cts.Token);
                }
            }
            MessageBox.Show("Копирование завершено.");
        }
        private async Task CopyFileAsync(FileStream source, FileStream destination, long totalSize, CancellationToken token)
        {
            int bufferSize = 1024 * 1024; 
            byte[] buffer = new byte[bufferSize];

            long totalReadBytes = 0;

            while (totalReadBytes < totalSize)
            {
                pauseEvent.Wait();

                if (token.IsCancellationRequested)
                {
                    break;
                }

                int bytesToRead = (int)Math.Min(bufferSize, totalSize - totalReadBytes);
                int bytesRead = await source.ReadAsync(buffer, 0, bytesToRead, token);
                if (bytesRead == 0)
                    break;

                await destination.WriteAsync(buffer, 0, bytesRead, token);

                totalReadBytes += bytesRead;

                lock (lockObject)
                {
                    totalCopiedBytes += bytesRead;
                }
                UpdateProgress();
            }
        }

        private void UpdateProgress()
        {
            long copied;
            lock (lockObject)
            {
                copied = totalCopiedBytes;
            }

            int progressPercent = (int)((double)copied / totalBytes * 100);
            if (progressPercent > 100) progressPercent = 100;

            this.Invoke((MethodInvoker)(() =>
            {
                progressBar.Value = progressPercent;
            }));
        }
    }
}
