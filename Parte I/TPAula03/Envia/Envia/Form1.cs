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

namespace Envia
{
    public partial class Form1 : Form
    {
        //Socket de Enviar pro 9060
        Socket socketEnviar = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
        IPEndPoint enderecoEnviar = new IPEndPoint(IPAddress.Parse("172.16.212.20"), 9070);
        // 127.0.0.1

        //Socket de Receber do 9070
        Socket socketReceber = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
        EndPoint enderecoReceber = new IPEndPoint(IPAddress.Parse("172.16.212.19"), 9060);
        byte[] data = new byte[1024];
        int qtdbytes;
        Thread mythread;
        public Form1()
        {
            InitializeComponent();
            socketReceber.Bind(enderecoReceber);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Diego escreveu: " + textBox1.Text);
            socketEnviar.SendTo(Encoding.ASCII.GetBytes("Diego escreveu: " + textBox1.Text), enderecoEnviar);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            socketEnviar.Close();
            socketReceber.Close();
        }

        private void meuProcesso()
        {
            while (true)
            {
                qtdbytes = socketReceber.ReceiveFrom(data, ref enderecoReceber);
                listBox1.Invoke((Action)delegate ()
                {
                    listBox1.Items.Add(Encoding.ASCII.GetString(data, 0, qtdbytes));
                });
            }
        }
        private void button2_Click(object sender, EventArgs e)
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

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
