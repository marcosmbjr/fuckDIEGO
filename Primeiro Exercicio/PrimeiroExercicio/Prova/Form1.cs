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
            float somatotalpeso = 0;
            float somatotalvalor = 0;
            Cliente.setCNPJ(textBox1.Text);
            VendaCliente.setCNPJ(textBox1.Text);
            BLL.validaCNPJ();
            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
            else
            {
                textBox2.Text = Cliente.getNome();

                BLL.getProximo();
                while (!Erro.getErro())
                {
                    listBox1.Items.Add(VendaCliente.getData());
                    listBox2.Items.Add(VendaCliente.getToneladas());
                    listBox3.Items.Add(VendaCliente.getValor());
                    BLL.getProximo();
                }
                for (int i = 0; i < listBox2.Items.Count; i++)
                {
                    somatotalpeso += float.Parse(listBox2.Items[i].ToString());
                
                }
                for (int i = 0; i < listBox3.Items.Count; i++)
                {
                    somatotalvalor += float.Parse(listBox3.Items[i].ToString());
                }
                textBox3.Text = somatotalpeso.ToString("F2");
                textBox4.Text = somatotalvalor.ToString("F2");
            }
            

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
