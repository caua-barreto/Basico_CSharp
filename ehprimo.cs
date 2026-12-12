//=======================================================

void separar()
    {
        string separador = "\n===============================\n";

        Console.WriteLine(separador);
    }

//=======================================================

void ehprimo(int numero, int raiz)
{
    bool controle = false;

    for (int i = 2; i<=raiz; i++)
    {
        if(numero%i ==0)
        {
            controle = true;
        }
    }
    
    if (controle == true)
    {
        Console.WriteLine($"O número {numero} não é primo.");
    }
    else
    {
        Console.WriteLine($"O número {numero} é primo.");
    }
}


//=======================================================

void tabuada(int numero)
{
    for(int i = 1; i<=10; i++)
    {
        Console.WriteLine($"{numero} x {i} = {numero*i}");
    }
}

//=======================================================
separar();

bool condicao = false;

while (condicao != true)
{
    Console.WriteLine("Digite um numero inteiro: ");

    condicao = (int.TryParse(Console.ReadLine(),out int numero)) && (numero > 0);


    if(condicao)
    {

        int raiz = (int)Math.Floor(Math.Sqrt(numero));

          ehprimo(numero,raiz);

          separar();

          tabuada(numero);

          separar();

    }

    else
    {
        Console.WriteLine("Digite um numero valido!");
    }



}


