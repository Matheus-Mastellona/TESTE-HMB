using System;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Teste
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            string textoDoUsuario = txtTexto.Text;

            // Variável com o nome consistente
            int quantidadeDeBuracos = BuracosNoTexto(textoDoUsuario);

            string buracoPlural = quantidadeDeBuracos == 1 ? "buraco" : "buracos";

            lblResultado.Text = $"O texto '{textoDoUsuario}' possui {quantidadeDeBuracos} {buracoPlural}.";
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string nomeDoArquivo = "Saida.txt";
            string caminhoDoArquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nomeDoArquivo);

            try
            {
                string textoDigitado = txtTexto.Text;

                int quantidadeDeBuracos = BuracosNoTexto(textoDigitado);

                string conteudoParaSalvar = $"Texto digitado: {textoDigitado}\nQuantidade de buracos: {quantidadeDeBuracos}";

                File.WriteAllText(caminhoDoArquivo, conteudoParaSalvar);

                MessageBox.Show($"O resultado foi salvo com sucesso em:\n{caminhoDoArquivo}", "Salvo com Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao salvar o arquivo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int BuracosNoTexto(string texto)
        {
            string textoSemAcentos = RemoverAcentos(texto);
            string textoNormalizado = textoSemAcentos.ToUpper();

            int quantidadeDeBuracos = 0;

            foreach (char caractere in textoNormalizado)
            {
                switch (caractere)
                {
                    case 'A':
                    case 'D':
                    case 'O':
                    case 'P':
                    case 'Q':
                    case 'R':
                        quantidadeDeBuracos += 1;
                        break;
                    case 'B':
                        quantidadeDeBuracos += 2;
                        break;
                    default:
                        break;
                }
            }
            return quantidadeDeBuracos;
        }

        private string RemoverAcentos(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);

            foreach (char c in textoNormalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}