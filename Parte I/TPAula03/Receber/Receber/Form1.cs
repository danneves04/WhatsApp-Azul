using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Receber
{
    public partial class ChatDanilo : Form
    {
        //Socket Envia para o 9070
        Socket socketEnviar = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
        IPEndPoint enderecoEnviar = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9070);
        //Socket Recebe do 9060
        Socket socketreceber = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
        EndPoint endereco = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9060);
        byte[] data = new byte[1024];
        int qtdbytes;
        Thread mythread;
        public ChatDanilo()
        {
            InitializeComponent();
            socketreceber.Bind(endereco);
        }
        private void meuProcesso()
        {
            while (true)
            {
                qtdbytes = socketreceber.ReceiveFrom(data, ref endereco);
                listBox1.Invoke((Action)delegate ()
                {
                    listBox1.Items.Add(Encoding.ASCII.GetString(data, 0, qtdbytes));
                });
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button aux = (Button)sender;

            if (aux.Text == "Ativar Recebimento")
            {
                aux.Text = "Desativar Recebimento";
                mythread = new Thread(new ThreadStart(this.meuProcesso));
                mythread.Start();
            }
            else
            {
                aux.Text = "Ativar Recebimento";
                mythread.Abort();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            socketreceber.Close();
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Danilo escreveu: " + textBox1.Text);
            socketEnviar.SendTo(Encoding.ASCII.GetBytes("Danilo escreveu: " + textBox1.Text), enderecoEnviar);
        }
    }
}
