using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZebraPrinterTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupGrid();
            txtNetworkCIDR.Text = "192.168.1.0/24"; // Výchozí ukázka
            txtTerminalCommand.Text = "~HS";        // Výchozí příkaz pro status tiskárny
        }

        private void SetupGrid()
        {
            dgvPrinters.ColumnCount = 5;
            dgvPrinters.Columns[0].Name = "Název";
            dgvPrinters.Columns[1].Name = "IP Adresa";
            dgvPrinters.Columns[2].Name = "MAC Adresa";
            dgvPrinters.Columns[3].Name = "Model";
            dgvPrinters.Columns[4].Name = "Firmware";
            dgvPrinters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrinters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrinters.MultiSelect = false;

            // Událost: Když uživatel klikne na řádek v Gridu, přenese se IP do terminálu
            dgvPrinters.CellClick += DgvPrinters_CellClick;
        }

        private void DgvPrinters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPrinters.Rows[e.RowIndex].Cells[1].Value != null)
            {
                // Vezme IP adresu ze sloupce 1 a vloží ji do textového pole pro příkazy
                txtCommandIP.Text = dgvPrinters.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        #region Síťové skenování tiskáren

        private async void btnScan_Click(object sender, EventArgs e)
        {
            string cidrInput = txtNetworkCIDR.Text.Trim();

            if (!TryParseCIDR(cidrInput, out IPAddress startIP, out IPAddress mask, out List<string> ipList))
            {
                MessageBox.Show("Zadejte prosím síť v platném formátu IP/Subnet (např. 192.168.1.0/24)",
                                "Chyba vstupu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblSubnetInfo.Text = $"Maska sítě: {mask} (Celkem IP k testu: {ipList.Count})";
            btnScan.Enabled = false;
            dgvPrinters.Rows.Clear();

            List<Task> tasks = new List<Task>();

            foreach (string ip in ipList)
            {
                tasks.Add(Task.Run(() => CheckDevice(ip)));
            }

            await Task.WhenAll(tasks);

            btnScan.Enabled = true;
            MessageBox.Show("Skenování sítě dokončeno.", "Hotovo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CheckDevice(string ipAddress)
        {
            try
            {
                // VYNECHÁVÁME PING.
                // Zkoušíme rovnou otevřít TCP port 9100. Pokud tiskárna žije, port bude otevřený.
                // Mírně jsme zvýšili timeout na 300ms, aby měla tiskárna v zatížené síti čas odpovědět.
                if (IsPortOpen(ipAddress, 9100, 300))
                {
                    // Pokusíme se získat MAC adresu z ARP tabulky systému Windows
                    string mac = GetMacAddress(ipAddress);
                    string hostname = GetHostName(ipAddress);

                    // Dotaz na tiskárnu přes TCP na její Model a Firmware
                    GetZebraDetails(ipAddress, out string model, out string firmware);

                    // PODMÍNKA PRO ZOBRAZENÍ:
                    // Pokud tiskárna vrátila model/firmware, NEBO pokud její MAC odpovídá Zebře,
                    // tak ji přidáme. Tím zajistíme, že se zobrazí i v případě, že ARP (MAC) selže.
                    if (model != "Zebra Printer" || firmware != "Neznámý" || IsZebraMac(mac))
                    {
                        dgvPrinters.Invoke((MethodInvoker)delegate
                        {
                            dgvPrinters.Rows.Add(hostname, ipAddress, mac, model, firmware);
                        });
                    }
                }
            }
            catch
            {
                // Ignorovat chyby u adres, kde nic neodpovědělo
            }
        }

        private void GetZebraDetails(string ipAddress, out string model, out string firmware)
        {
            model = "Zebra Printer";
            firmware = "Neznámý";

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    var result = client.BeginConnect(ipAddress, 9100, null, null);
                    if (!result.AsyncWaitHandle.WaitOne(300)) return;
                    client.EndConnect(result);

                    using (NetworkStream stream = client.GetStream())
                    {
                        stream.ReadTimeout = 500;
                        stream.WriteTimeout = 500;

                        byte[] zplCommand = Encoding.ASCII.GetBytes("~HI\r\n");
                        stream.Write(zplCommand, 0, zplCommand.Length);

                        byte[] buffer = new byte[1024];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string response = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                        if (!string.IsNullOrEmpty(response))
                        {
                            string cleanResponse = response.Replace("\x02", "").Replace("\x03", "").Trim();
                            if (cleanResponse.Contains(","))
                            {
                                string[] parts = cleanResponse.Split(',');
                                if (parts.Length > 0) model = parts[0].Trim();
                                if (parts.Length > 1) firmware = parts[1].Trim();
                            }
                            else
                            {
                                model = cleanResponse;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        #endregion

        #region NOVINKA: Terminál a odesílání vlastních příkazů

        private async void btnSendCommand_Click(object sender, EventArgs e)
        {
            string targetIP = txtCommandIP.Text.Trim();
            string command = txtTerminalCommand.Text; // Nezkracovat o Trim, ZPL může vyžadovat konce řádků

            if (string.IsNullOrEmpty(targetIP))
            {
                MessageBox.Show("Zadejte nebo vyberte IP adresu tiskárny.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSendCommand.Enabled = false;
            txtTerminalResponse.Text = "Odesílám příkaz a čekám na odpověď...";

            // Spuštění síťové komunikace na pozadí, aby nezatuhlo UI
            string response = await Task.Run(() => SendZplAndReceiveResponse(targetIP, command));

            txtTerminalResponse.Text = response;
            btnSendCommand.Enabled = true;
        }

        private string SendZplAndReceiveResponse(string ip, string command)
        {
            if (!command.EndsWith("\r\n"))
            {
                command += "\r\n";
            }

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    var result = client.BeginConnect(ip, 9100, null, null);
                    if (!result.AsyncWaitHandle.WaitOne(1500))
                    {
                        return "Chyba: Nepodařilo se připojit k tiskárně (Timeout).";
                    }
                    client.EndConnect(result);

                    using (NetworkStream stream = client.GetStream())
                    {
                        stream.ReadTimeout = 2000;
                        stream.WriteTimeout = 1000;

                        // ZMĚNA: Použijeme kódování Windows-1250 (střední Evropa) namísto ASCII
                        // To zajistí, že se 'č', 'í', 'š' správně převedou na bajty, kterým tiskárna rozumí
                        Encoding czechEncoding = Encoding.GetEncoding(1250);
                        byte[] dataToSend = czechEncoding.GetBytes(command);

                        stream.Write(dataToSend, 0, dataToSend.Length);

                        byte[] buffer = new byte[4096];
                        StringBuilder fullResponse = new StringBuilder();

                        System.Threading.Thread.Sleep(200);

                        if (stream.DataAvailable)
                        {
                            do
                            {
                                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                                // Odpověď z tiskárny přečteme také v českém kódování (pro jistotu)
                                string part = czechEncoding.GetString(buffer, 0, bytesRead);
                                fullResponse.Append(part);
                            }
                            while (stream.DataAvailable);
                        }
                        else
                        {
                            return "Příkaz pro tisk štítku byl úspěšně odeslán.";
                        }

                        string cleanResult = fullResponse.ToString()
                            .Replace("\x02", "[STX]\r\n")
                            .Replace("\x03", "\r\n[ETX]");

                        return cleanResult;
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Chyba komunikace: {ex.Message}";
            }
        }

        #endregion

        #region Pomocné síťové funkce

        private bool IsPortOpen(string ip, int port, int timeout)
        {
            using (TcpClient client = new TcpClient())
            {
                try
                {
                    var result = client.BeginConnect(ip, port, null, null);
                    if (!result.AsyncWaitHandle.WaitOne(timeout)) return false;
                    client.EndConnect(result);
                    return true;
                }
                catch { return false; }
            }
        }

        private string GetHostName(string ipAddress)
        {
            try
            {
                IPHostEntry entry = Dns.GetHostEntry(ipAddress);
                if (entry != null && !string.IsNullOrEmpty(entry.HostName))
                    return entry.HostName;
            }
            catch { }
            return "Tiskárna";
        }

        [DllImport("iphlpapi.dll", ExactSpelling = true)]
        public static extern int SendARP(uint DestIP, uint SrcIP, byte[] pMacAddr, ref uint PhyAddrLen);

        private string GetMacAddress(string ipAddress)
        {
            try
            {
                IPAddress ip = IPAddress.Parse(ipAddress);
                byte[] macAddr = new byte[6];
                uint macLen = (uint)macAddr.Length;
                uint destIP = BitConverter.ToUInt32(ip.GetAddressBytes(), 0);

                if (SendARP(destIP, 0, macAddr, ref macLen) == 0)
                {
                    string[] macBytes = new string[macLen];
                    for (int i = 0; i < macLen; i++)
                        macBytes[i] = macAddr[i].ToString("X2");
                    return string.Join(":", macBytes);
                }
            }
            catch { }
            return "Neznámá";
        }

        private bool IsZebraMac(string mac)
        {
            if (string.IsNullOrEmpty(mac) || mac == "Neznámá") return true;
            string cleanMac = mac.Replace(":", "").ToUpper();
            string[] zebraOuis = { "00074D", "00059A", "40CFC0", "84248D", "001970", "002258" };

            foreach (var oui in zebraOuis)
                if (cleanMac.StartsWith(oui)) return true;

            return false;
        }

        private bool TryParseCIDR(string cidr, out IPAddress startIP, out IPAddress mask, out List<string> ipList)
        {
            startIP = null;
            mask = null;
            ipList = new List<string>();

            try
            {
                string[] parts = cidr.Split('/');
                if (parts.Length != 2) return false;

                if (!IPAddress.TryParse(parts[0], out IPAddress ipAddress)) return false;
                if (!int.TryParse(parts[1], out int subnetBits) || subnetBits < 0 || subnetBits > 32) return false;

                uint maskBytes = 0xFFFFFFFF << (32 - subnetBits);
                byte[] maskIpBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((int)maskBytes));
                mask = new IPAddress(maskIpBytes);

                byte[] ipBytes = ipAddress.GetAddressBytes();
                byte[] startIpBytes = new byte[4];
                byte[] endIpBytes = new byte[4];

                for (int i = 0; i < 4; i++)
                {
                    startIpBytes[i] = (byte)(ipBytes[i] & maskIpBytes[i]);
                    endIpBytes[i] = (byte)(ipBytes[i] | ~maskIpBytes[i]);
                }

                uint startUint = BitConverter.ToUInt32(ReverseBytes(startIpBytes), 0);
                uint endUint = BitConverter.ToUInt32(ReverseBytes(endIpBytes), 0);

                startIP = new IPAddress(startIpBytes);

                for (uint u = startUint + 1; u < endUint; u++)
                {
                    byte[] currentIpBytes = BitConverter.GetBytes(u);
                    Array.Reverse(currentIpBytes);
                    ipList.Add(new IPAddress(currentIpBytes).ToString());
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private byte[] ReverseBytes(byte[] inArray)
        {
            byte[] temp = (byte[])inArray.Clone();
            Array.Reverse(temp);
            return temp;
        }

        #endregion
    }
}