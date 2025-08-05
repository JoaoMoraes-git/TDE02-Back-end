Console.WriteLine("Digite um número:");
double numeroUm = Convert.ToDouble(Console.ReadLine());
Console.WriteLine($"Digite o segundo número:");
double numeroDois = Convert.ToDouble(Console.ReadLine());

double soma = numeroUm + numeroDois;
double subtracao = numeroUm - numeroDois;
double multiplicacao = numeroUm * numeroDois;
double divisao = numeroUm / numeroDois;

string resultConcatenado = "A soma é = " + soma + "!";
string resultInterpolado = $"O resultado final é = {subtracao}!";
string resultMulti = $"O resultado da multiplicação é = {multiplicacao}!";
string resultPlaceholder = string.Format("A divisão é = {0}", divisao);
string resultPlaceholders = string.Format("A soma é = {0}\nA subtração é {1}", soma, subtracao);

Console.WriteLine(resultConcatenado);
Console.WriteLine(resultInterpolado);
Console.WriteLine(resultMulti);
Console.WriteLine(resultPlaceholder);
Console.WriteLine(resultPlaceholders);



