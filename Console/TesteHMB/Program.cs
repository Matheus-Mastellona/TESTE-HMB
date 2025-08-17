using System;
using System.Globalization;
using System.Text;

public class Program
{
    private static int BuracosNoTexto(String texto)
    {
        string textoSemAcentos = RemoverAcentos(texto);
        string textoNormalizado = textoSemAcentos.ToUpper();
        int quantidadeDeBuracos = 0;

        foreach (char caractere in textoNormalizado)
        {
            switch (caractere)
            {
                // Letras com 1 buraco
                case 'A':
                case 'D':
                case 'O':
                case 'P':
                case 'Q':
                case 'R':
                    quantidadeDeBuracos += 1;
                    break;
                // Letra com 2 buracos
                case 'B':
                    quantidadeDeBuracos += 2;
                    break;
                // As demais letras 
                default:
                    break;
            }
        }
        return quantidadeDeBuracos;
    }

    private static string RemoverAcentos(string texto)
    {
        if (string.IsNullOrEmpty(texto))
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

    public static void Main(string[] args)
    {
        Console.WriteLine("Bem vindo ao programa: Buracos no Texto.");
        Console.Write("Informe o seu texto para o cálculo de buracos: ");
        string texto = Console.ReadLine();

        int buracos = BuracosNoTexto(texto);

        string buracoPlural = buracos == 1 ? "buraco" : "buracos";

        Console.WriteLine($"O texto '{texto}', possui {buracos} {buracoPlural}.");
    }
}