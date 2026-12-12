using System.Globalization;
using System.Text;

string remover_acentos(string texto)
{
    var sem_acentos = texto.Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

    return new string(sem_acentos.ToArray());
}

//=======================================================

void separar()
    {
        string separador = "\n===============================\n";

        Console.WriteLine(separador);
    }

//=======================================================

void contar_letras(string frase)
{
    int total_carac = frase.Length;

    Console.WriteLine($"Número de caracteres: {total_carac}");


    //=========================================

    int total_util = total_carac;

    List<char> carac_nao_desejados = new List<char> { ' ', '.', ',', '!', '?', ';', ':', '-', '_', '(', ')', '[', ']', '{', '}', '"', '\'' };

    foreach (char letra in frase.ToLower())
    {
        if (carac_nao_desejados.Contains(letra))
        {
         total_util-=1;
         }


    }

    Console.WriteLine($"Número de caracteres sem espaços e pontuação: {total_util}");

    separar();
}

void palindromo(string frase)
{

    string frase_invertida = new string(frase.Reverse().ToArray());

    frase_invertida = normalizar(frase_invertida);

    frase = normalizar(frase);

    if (frase == frase_invertida)
    {
    
        Console.WriteLine("A frase é um palíndromo.");
    }
    else
    {
        Console.WriteLine("A frase não é um palíndromo.");
    }
    
    separar();
}

void contar_palavras(string frase)
{
    int counter = 0;

    foreach(char letra in frase.Split(' '))
    {
        if (letra ==' ')
        {
            counter++;
        }
    }

    Console.WriteLine($"Número de palavras: {counter}");

    separar();
}

void contar_vogais(string frase)
{
    List<char> vogais = new List<char> {'a','e','i','o','u'};

    int total_vogais = 0;

    foreach (char letra in frase.ToLower())
    {
        if (vogais.Contains(letra))
        {
            total_vogais+=1;
        }
    }

    Console.WriteLine($"Número de vogais: {total_vogais}");

    separar();
}

string normalizar (string frase)
{
    frase = frase.ToLowerInvariant();

    return frase;
}

//=separar();

Console.WriteLine("Digite sua frase:");

string frase = Console.ReadLine();

palindromo(frase);
contar_letras(frase);
contar_palavras(frase);
contar_vogais(frase);


