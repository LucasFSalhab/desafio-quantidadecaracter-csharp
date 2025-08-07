

    class ExQuantidadeCaracter
{
    static void Main(String[] args)
    {
        CharQuant();
    }

    static string CharQuant()
    {
        Console.WriteLine("Digite uma ou mais palavras: ");
        string entrada = Console.ReadLine();

        string semEspacos = entrada.Replace(" ", "");

        int quantidadeCaracteres = semEspacos.Length;

        Console.WriteLine($"A quantidade de caracteres (sem contar espaços) é: {quantidadeCaracteres}");


        return "";
    }
}