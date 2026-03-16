using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExcelDataReader;

namespace excel
{
    public partial class Form1 : Form
    {
        private TcpListener _server;
        private bool _isServerRunning = false;

        public Form1()
        {
            InitializeComponent();
            txtIp.Text = "127.0.0.1";
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
            this.btnSendRequest.Click += new System.EventHandler(this.btnSendRequest_Click);
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel Files|*.xlsx;*.xls" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtExcelPath.Text = ofd.FileName;
            }
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {

            lstLogs.Items.Add("ТЕСТ: Натиснуто кнопку!");

            if (string.IsNullOrEmpty(txtExcelPath.Text))
            {
                MessageBox.Show("Спочатку виберіть Excel файл!");
                return;
            }

            _server = new TcpListener(IPAddress.Any, 9999);
            _server.Start();
            _isServerRunning = true;
            lstLogs.Items.Add("Сервер запущено на порту 9999...");
            btnStartServer.Enabled = false;
            _ = Task.Run(async () =>
            {
                while (_isServerRunning)
                {
                    try
                    {
                        TcpClient client = await _server.AcceptTcpClientAsync();
                        HandleClient(client);
                    }
                    catch { /* Сервер зупинено */ }
                }
            });
        }

        private async void HandleClient(TcpClient client)
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                this.Invoke(new Action(() => lstLogs.Items.Add($"Запит: {request}")));

                string response = ProcessExcelSearch(request);

                byte[] responseData = Encoding.UTF8.GetBytes(response);
                await stream.WriteAsync(responseData, 0, responseData.Length);
            }
        }

        private string ProcessExcelSearch(string request)
        {
            string[] products = request.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder sb = new StringBuilder();
            double totalSum = 0;

            try
            {
                using (var stream = File.Open(txtExcelPath.Text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet();
                    var table = result.Tables[0];

                    foreach (string p in products)
                    {
                        string target = p.Trim().ToLower();
                        bool found = false;

                        foreach (DataRow row in table.Rows)
                        {
                            if (row[0]?.ToString().ToLower() == target)
                            {
                                double price = Convert.ToDouble(row[1]);
                                sb.AppendLine($"{row[0]}: {price} грн.");
                                totalSum += price;
                                found = true;
                                break;
                            }
                        }
                        if (!found) sb.AppendLine($"{p.Trim()}: Не знайдено");
                    }
                }
                sb.AppendLine($"---");
                sb.AppendLine($"Разом: {totalSum} грн.");
                return sb.ToString();
            }
            catch (Exception ex) { return "Помилка Excel: " + ex.Message; }
        }

        private async void btnSendRequest_Click(object sender, EventArgs e)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(txtIp.Text, 9999);
                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] data = Encoding.UTF8.GetBytes(txtRequest.Text);
                        await stream.WriteAsync(data, 0, data.Length);

                        byte[] buffer = new byte[2048];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        lblResult.Text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка клієнта: " + ex.Message);
            }
        }
    }
}