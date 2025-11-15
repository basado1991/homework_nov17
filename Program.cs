Console.WriteLine("100 цифр числа пи");

int i = 0;
foreach(int x in new PiDigits()) {
	if(i == 100) break;
	Console.Write($"{x}");
	i++;
}


Console.WriteLine("\n\n100 простых чисел");
i = 0;
foreach(int x in new PrimeNumbers()) {
	if(i == 100) break;
	Console.Write($"{x} ");
	i++;
}

Console.WriteLine();
