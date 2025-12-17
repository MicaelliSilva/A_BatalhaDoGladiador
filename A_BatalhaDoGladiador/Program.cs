var gladiador = 100;
var orc = 120;
var pocao = 3;
var opcao = 3;
var rodada = 1;
Random dado = new Random();

while (gladiador > 0 && orc > 0)
{
    Console.WriteLine("-----rodada " + rodada + ":-----\n");
    rodada++;
    Console.WriteLine("Gladiador tem " + gladiador + " de vida, " + "e " + pocao +
        " pocao, " + "O orc tem " + orc + " de vida.");

    Console.WriteLine("\nO que voce deseja fazer?");

    Console.WriteLine("1- Atacar" + " 2- Defender" + " 3- Usar pocao");
    opcao = int.Parse(Console.ReadLine());

    int danoGladiador = dado.Next(10, 21);
    int danoOrc = dado.Next(15, 21);

    switch (opcao)
    {
        case 1:
            orc -= danoGladiador;
            Console.WriteLine("\nVoce atacou o orc e causou um dano de: " + danoGladiador);
            if (orc > 0)
            {
                gladiador -= danoOrc;
                Console.WriteLine("O Orc atacou voce e causou um dano de: " + danoOrc + "\n");
            }
            break;

        case 2:
            gladiador -= danoOrc / 2;
            Console.WriteLine("\nVoce se defendeu e recebeu apenas metade do dano: " + (danoOrc / 2) + "\n");
            break;

        case 3:
            if (pocao == 0)
            {
                Console.WriteLine("\nVoce nao possui mais pocoes, escolha outra opcao.\n");
                opcao = int.Parse(Console.ReadLine());
                break;
            }
            gladiador += 30;
            pocao -= 1;

            if (gladiador > 100)
            {
                gladiador = 100;
            }
            else
            {
                Console.WriteLine("\nVoce usou uma poção e recuperou 30 de vida");
                gladiador -= danoOrc;
                Console.WriteLine("O Orc atacou voce e causou um dano de: " + danoOrc + "\n");
            }
            break;
    }
}

if (gladiador <= 0)
{
    Console.WriteLine("\nDerrota! Você caiu na arena.");
}
else
{
    Console.WriteLine("\nVitoria! O orc foi derrotado.");
}