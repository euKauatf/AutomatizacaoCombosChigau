using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutomatizacaoChigau
{
    public partial class frm_automatchigau : Form
    {
        public frm_automatchigau()
        {
            InitializeComponent();
        }

        private void Alterar_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Label lbl = this.Controls[btn.Tag.ToString()] as Label;

            int delta = btn.Name.Contains("plus") ? 1 : -1;

            AlterarQuantidade(lbl, delta);
        }


        private void AlterarQuantidade(Label label, int delta)
        {
            if (!int.TryParse(label.Text, out int valor))
                valor = 0;

            if (valor + delta < 0)
            {
                MessageBox.Show("A quantidade não pode ser menor do que 0");
                return;
            }

            label.Text = (valor + delta).ToString();

            AtualizarTotalFeitos();
        }

        private void btn_concluirPedidos_Click(object sender, EventArgs e)
        {
            if (lbl_statusN.Text != "Atingido")
            {
                MessageBox.Show("Ainda há produtos a serem concluídos");
                return;
            }
            foreach (Control control in this.Controls)
            {
                if (control is Label lbl && lbl.Name.StartsWith("lbl_qtd"))
                {
                    lbl.Text = "0";
                }
            }

            AtualizarTotalFeitos();

            lbl_combosFeitosN.Text = (Convert.ToInt16(lbl_combosFeitosN.Text) + Convert.ToInt16(lbl_combosAtualN.Text)).ToString();
            lbl_combosAtualN.Text = "0";
            txt_qtdPedidos.Text = "";
        }

        private void lbl_concluirPedidos_Click(object sender, EventArgs e)
        {

        }

        private void txt_qtdPedidos_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txt_qtdPedidos.Text, out int qtd))
            {
                lbl_numTotal.Text = "0";
                return;
            }

            lbl_numTotal.Text = (qtd * 5).ToString();

            lbl_combosAtualN.Text = qtd.ToString();
        }

        private void AtualizarTotalFeitos()
        {
            int total = 0;

            foreach (Control control in this.Controls)
            {
                if (control is Label lbl && lbl.Name.StartsWith("lbl_qtd"))
                {
                    if (int.TryParse(lbl.Text, out int valor))
                    {
                        total += valor;
                    }
                }
            }

            lbl_feitosN.Text = total.ToString();

            if(lbl_feitosN.Text == lbl_numTotal.Text)
            {
                lbl_statusN.Text = "Atingido";
            }
            else
            {
                lbl_statusN.Text = "Pendente";
            }
        }

        private void btn_concluirDia_Click(object sender, EventArgs e)
        {
            if (lbl_numTotal.Text != "0" || lbl_feitosN.Text != "0")
            {
                MessageBox.Show("Ainda há pedidos a serem computados");
                return;
            }

            foreach (Control control in this.Controls)
            {
                if (control is Label lbl && lbl.Name.StartsWith("lbl_qtd"))
                {
                    lbl.Text = "0";
                }
                lbl_combosAtualN.Text = "0";
                txt_qtdPedidos.Text = "";
                lbl_combosFeitosN.Text = "0";
                lbl_feitosN.Text = "0";
            }
        }
    }
}
