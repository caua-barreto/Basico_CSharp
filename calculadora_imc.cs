

string separador = "\n================================zn";

void separar()
{
    Console.WriteLine(separador);
}

//====================================================

separar();

double altura = 0; double peso = 0;

while(altura <= 0 || peso <=0)
{
Console.WriteLine("Digite seu peso em kg:"); // pedindo o peso

double.TryParse(Console.ReadLine(), out peso); // lendo o peso

separar();

Console.WriteLine("Digite sua altura em cm:"); // pedindo o peso

double.TryParse(Console.ReadLine(), out altura); // lendo o peso

separar();
}

altura = altura/100; // convertendo para metros

double indice = peso / (altura*altura);

Console.WriteLine($"\nSeu IMC é {indice:F2}");

switch(indice)
{
    case < 18.5:
        Console.WriteLine("Abaixo do peso");
        break;
    case < 24.9:
        Console.WriteLine("Peso normal");
        break;
    case < 29.9:
        Console.WriteLine("Sobrepeso");
        break;
    case < 34.9:
        Console.WriteLine("Obesidade grau I");
        break;
    case < 39.9:
        Console.WriteLine("Obesidade grau II");
        break;
    case >= 40:
        Console.WriteLine("Obesidade grau III");
        break;

    default:
        Console.WriteLine("Erro");
        break;
}

