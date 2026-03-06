
	int numero;
	int contador = 0;

	do
	{
		Console.Write("Ingrese un número (0 para terminar): ");
		numero = int.Parse(Console.ReadLine());

		if (numero % 2 == 0 && numero != 0)
		{
			contador++;
		}

	} while (numero != 0);

	Console.WriteLine("Cantidad de números pares: " + contador);






