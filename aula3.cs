using System;

int n=333;

while (true)
{
     Console.WriteLine("Digite a senha: ");
     bool ok = int.TryParse(Console.ReadLine(), out n);

     if (ok && n==333)
     break;

     Console.WriteLine("Senha inválida");
}

Console.WriteLine("Parabéns, você digitou corretamente a senha que é "+n);