namespace Calculadora_IMC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtPeso_Enter(object sender, EventArgs e)
        {
            txtPeso.BackColor = Color.Red; //Destaca o campo de peso em vermelho
            txtAltura.BackColor = Color.White; //Remove o destaque da altura
        }

        private void txtAltura_Enter(object sender, EventArgs e)
        {
            txtAltura.BackColor = Color.Red; //Destaca o campo de altura em vermelho
            txtPeso.BackColor = Color.White; //Remove o destaque de peso
        }

        private void AddNumber(object sender, EventArgs e) 
        {
            //Adiciona número no campo ativo em vermelho
            if (txtPeso.BackColor == Color.Red)
            {
                txtPeso.Text += ((Button)sender).Text;
            }
            else if (txtAltura.BackColor == Color.Red)
            {
                txtAltura.Text += ((Button)sender).Text;
            }
        }

        private void button11_Click(object sender, EventArgs e) 
        {
            //limpa o campo ativo
            if (txtPeso.BackColor == Color.Red)
            {
                txtPeso.ResetText();
            }
            if (txtAltura.BackColor == Color.Red)
            {
                txtAltura.ResetText();
            }
        }

        private void AddComma(object sender, EventArgs e) //Adiciona vírgula no campo, se ainda não ter uma
        {
            if (txtPeso.BackColor == Color.Red)
            {
                if (!txtPeso.Text.Contains(","))
                {
                    txtPeso.Text += ((Button)sender).Text;
                }
            }
            else if (txtAltura.BackColor == Color.Red)
            {
                if (!txtAltura.Text.Contains(","))
                {
                    txtAltura.Text += ((Button)sender).Text;
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            //Verifica se o campo 'peso' está vazio
            if (String.IsNullOrEmpty(txtPeso.Text))
            {
                MessageBox.Show("O campo 'peso' não pode ficar vazio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            //Verifica se o campo 'altura' está vazio
            else if (String.IsNullOrEmpty(txtAltura.Text))
            {
                MessageBox.Show("O campo 'altura' não pode ficar vazio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //Converte os textos para números
            double peso = Convert.ToDouble(txtPeso.Text);
            double altura = Convert.ToDouble(txtAltura.Text);

            double imc = peso / (altura * altura); //Calcula o IMC

            //Mostra o resultado com 2 casas decimais
            txtIMC.Text = imc.ToString("F2"); 
            txtIMC.Visible = true;

            string situacao = string.Empty;

            //Condições para classificar o IMC
            if (imc < 19.1)
            {
                situacao = "Abaixo do peso";
            }
            else if (imc >= 19.1 && imc <= 25.8)
            {
                situacao = "Peso normal";
            }
            else if (imc >= 25.8 && imc <= 32.3)
            {
                situacao = "Acima do peso";
            }
            else if (imc >= 32.3)
            {
                situacao = "Obeso";
            }

            lblSituacao.Text = situacao.ToString(); //Mostra o resultado da clssificação no label
            
        }
    }
}
