using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimpleTCP;

using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SimpleTcpClient client;
        //TcpClient client2;
        //NetworkStream stream;

        private void Form1_Load(object sender, EventArgs e)
        {
            client = new SimpleTcpClient();
            client.StringEncoder = Encoding.ASCII;//Encoding.UTF8;
            client.DataReceived += Client_DataReceived;

            
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            btnConnect.Enabled = false;
            System.Net.IPAddress ip = System.Net.IPAddress.Parse(txtHost.Text);
            client.Connect(txtHost.Text, Convert.ToInt32(txtPort.Text));

            //client2 = new TcpClient("192.168.4.40", 5051);
            //stream = client2.GetStream();
        }

        private void Client_DataReceived(object sender, SimpleTCP.Message e)
        {
            txtStatus.Invoke((MethodInvoker)delegate ()
            {
                txtStatus.Text += e.MessageString;
            });
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            //client.WriteLineAndGetReply(txtMessage.Text + "\r\n", TimeSpan.FromSeconds(3));
            //client.WriteLine("\r\n" + txtMessage.Text + "\r\n"); //works on Haas
            client.WriteLine(txtMessage.Text); //Works on Tormach
            //stream = client.GetStream();
            //Byte[] data = System.Text.Encoding.ASCII.GetBytes(command);
            //stream.Write(data, 0, data.Length);

            //txtStatus.AppendText( SendMessage(txtMessage.Text));

        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            //connectionTest();
        }

        //public string SendMessage(string command)
        //{
        //    // Send command
        //    Byte[] data = System.Text.Encoding.ASCII.GetBytes(command);
        //    stream.Write(data, 0, data.Length);

        //    int milliseconds = 2000;
        //    Thread.Sleep(milliseconds);

        //    // Receive response
        //    string response = ReadMessage();

        //    return response;
        //}


    }
}
