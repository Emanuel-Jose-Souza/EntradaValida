int num;
Console.Write("Digite um numero entre 1 e 9(0 siginifica um cancelamento): ");
num = int.Parse(Console.ReadLine()!);

if(num >= 1 && num <= 9)
{
    Console.WriteLine("volte sempre");
}
else{
        while(num != 0)
                {
                 Console.Write("Digite um numero entre 1 e 9(0 siginifica um cancelamento): ");
                 num = int.Parse(Console.ReadLine()!);
    
                }
}