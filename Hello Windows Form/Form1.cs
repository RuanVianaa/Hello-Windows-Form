namespace Hello_Windows_Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double peso = Convert.ToDouble(txtPeso.Text);
            double altura = Convert.ToDouble(txtAltura.Text);
            double imc = peso / (altura * altura);
            lblResultado.Text = "Seu IMC é: " + imc.ToString("F2");
            if (imc < 18.5)
            {
                lblClassificacao.Text = "Classificação: Abaixo do peso";
            }
            else if (imc >= 18.5 && imc < 24.9)
            {
                lblClassificacao.Text = "Classificação: Peso normal";
            }
            else if (imc >= 25 && imc < 29.9)
            {
                lblClassificacao.Text = "Classificação: Sobrepeso";
            }
            else
            {
                lblClassificacao.Text = "Classificação: Obesidade";
			}
		}
    }
}
