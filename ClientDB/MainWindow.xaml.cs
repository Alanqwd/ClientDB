using Newtonsoft.Json;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ClientDB;

namespace ClientDB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    { 
        private const string ServerHost = "127.0.0.1";
        private const int ServerPort = 5000;
        public MainWindow()
        {
            InitializeComponent();
            LbPhones.SelectionChanged += LbPhones_SelectionChanged;
        }

        private async void BtnGetPhones_Click(object sender, RoutedEventArgs e)
        {
            var req = new RequestMessage { Action = "GetAll", Entity = "Phone", Payload = null };
            var resp = await SendRequestAsync(req);
            if (resp.Success)
            {
                var json = resp.Payload!.ToString()!;
                var phones = JsonConvert.DeserializeObject<List<Phone>>(JsonConvert.SerializeObject(resp.Payload))!;
                LbPhones.ItemsSource = phones;
            }
            else
            {
                MessageBox.Show(resp.Error ?? "Error");
            }
        }

        private void LbPhones_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (LbPhones.SelectedItem is Phone p)
            {
                TbId.Text = p.Id.ToString();
                TbTitle.Text = p.Title;
                TbCompanyId.Text = p.CompanyId.ToString();
                TbPrice.Text = p.Price.ToString();
            }
        }

        private async void BtnAddPhone_Click(object sender, RoutedEventArgs e)
        {
            var phone = new Phone
            {
                Title = TbTitle.Text,
                CompanyId = int.TryParse(TbCompanyId.Text, out var c) ? c : 0,
                Price = decimal.TryParse(TbPrice.Text, out var pr) ? pr : 0m
            };
            var req = new RequestMessage { Action = "Create", Entity = "Phone", Payload = phone };
            var resp = await SendRequestAsync(req);
            MessageBox.Show(resp.Success ? "Added" : resp.Error ?? "Error");
            if (resp.Success) BtnGetPhones_Click(null, null);
        }

        private async void BtnUpdatePhone_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TbId.Text, out var id)) { MessageBox.Show("Select item"); return; }
            var phone = new Phone
            {
                Id = id,
                Title = TbTitle.Text,
                CompanyId = int.TryParse(TbCompanyId.Text, out var c) ? c : 0,
                Price = decimal.TryParse(TbPrice.Text, out var pr) ? pr : 0m
            };
            var req = new RequestMessage { Action = "Update", Entity = "Phone", Payload = phone };
            var resp = await SendRequestAsync(req);
            MessageBox.Show(resp.Success ? "Updated" : resp.Error ?? "Error");
            if (resp.Success) BtnGetPhones_Click(null, null);
        }

        private async void BtnDeletePhone_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TbId.Text, out var id)) { MessageBox.Show("Select item"); return; }
            var req = new RequestMessage { Action = "Delete", Entity = "Phone", Payload = id };
            var resp = await SendRequestAsync(req);
            MessageBox.Show(resp.Success ? "Deleted" : resp.Error ?? "Error");
            if (resp.Success) BtnGetPhones_Click(null, null);
        }

        private async Task<ResponseMessage> SendRequestAsync(RequestMessage req)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(ServerHost, ServerPort);
                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                using var reader = new StreamReader(stream, Encoding.UTF8);

                var json = JsonConvert.SerializeObject(req);
                await writer.WriteLineAsync(json);
                var respLine = await reader.ReadLineAsync();
                var resp = JsonConvert.DeserializeObject<ResponseMessage>(respLine!);
                return resp!;
            }
            catch (Exception ex)
            {
                return new ResponseMessage { Success = false, Error = ex.Message };
            }
        }
    }



}