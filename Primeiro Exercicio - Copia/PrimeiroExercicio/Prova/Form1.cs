using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prova
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BLL.conecta();
            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            BLL.desconecta();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chart1.Series[0].Points.Clear();
            float somatotal = 0;
            
            Cliente.setCNPJ(textBox1.Text);
            VendaCliente.setCNPJ(textBox1.Text);
            BLL.validaCNPJ();
            BLL.getProximo();
            textBox2.Text = Cliente.getNome();
            while (!Erro.getErro())
            {
                /*listBox1.Items.Add(VendaCliente.getData());
                listBox2.Items.Add(VendaCliente.getToneladas());
                listBox3.Items.Add(VendaCliente.getValor());

                somatotalpeso += float.Parse(VendaCliente.getToneladas());
                somatotalvalor += float.Parse(VendaCliente.getValor());*/
                if (radioButton1.Checked){
                    chart1.Series[0].Points.AddXY(VendaCliente.getData(), VendaCliente.getToneladas());
                    somatotal += float.Parse(VendaCliente.getToneladas());


                }
                else
                {
                    chart1.Series[0].Points.AddXY(VendaCliente.getData(), VendaCliente.getValor());
                    somatotal += float.Parse(VendaCliente.getValor());
                }
                BLL.getProximo();
            }






            textBox3.Text = somatotal.ToString("F2");

            }

        }

        
    }

