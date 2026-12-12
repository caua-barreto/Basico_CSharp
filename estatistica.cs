var precos = new List<decimal>
{
    38.00m, 39.00m, 40.00m, 41.00m, 42.00m,
    43.00m, 44.00m, 45.00m, 46.00m, 47.00m
};


string lista_ordenada = new List<decimal>(precos).OrderBy(x => x).ToList();


//=======================================================

void separar()
    {
        string separador = "\n===============================\n";

        Console.WriteLine(separador);
    }

//=======================================================


decimal media (List<decimal> precos)
{
    int tamanho_lista = precos.Count;

    decimal soma = precos.Sum();

    decimal media = soma/tamanho_lista;

    return media;

}

double desvio_padrao(List<decimal> precos)
{
   var quadrados_dif = new List<decimal>(precos).Select(x=> Math.Pow(x-precos.Avarage(),2)).ToList();

   double std = Math.Sqrt(quadrados_dif.Sum()/(precos.Count()-1));

   return std;
}


List <decimal> especiais(List<decimal> precos)
{
    decimal media = precos.Average();

    return List<decimal>(precos).Where(x => x> media).ToList();
}

decimal mediana(List<decimal> precos)
{
    int tamanho_lista = precos.Count();

    if(tamanho_lista % 2 ==0)
    {
        int meio = tamanho_lista/2;

        return (precos[meio-1] + precos[meio])/2;
    }
    else
    {
        int meio = tamanho_lista/2;

        return precos[meio];
    }
}
//=======================================================

Console.WriteLine($"Precos: {precos.Count()}");

Console.WriteLine($"Mínimo: {precos.Min()}");

Console.WriteLine($"Máximo: {precos.Max()}");

Console.WriteLine($"Média: {media:F2}");

Console.WriteLine($"Mediana: {mediana(precos):F2}");

Console.WriteLine($"Desvio Padrao: {desvio_padrao(precos):F2}");

Console.WriteLine($"Acima da media: {especiais(precos)}");