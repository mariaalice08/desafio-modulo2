using System.Threading;

namespace desafio_modulo2
{
    
    public enum TipoClasse
    {
        Guerreiro,
        Mago,
        Arqueiro
    }

    internal class Program
    {
        static Heroi heroi;

        static void Main(string[] args)
        {
            Console.Write("Digite o nome do seu herói: ");
            string nomeHeroi = Console.ReadLine();

            Console.WriteLine("Escolha a classe do seu herói:");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");
            int resultado;
            int.TryParse(Console.ReadLine(), out resultado);

            do
            {
                switch (resultado)
                {
                    case 1:
                        heroi = new Heroi(nomeHeroi, 300, 50, classe: TipoClasse.Guerreiro);
                        break;
                    case 2:
                        heroi = new Heroi(nomeHeroi, 100, 05, classe: TipoClasse.Mago);
                        break;
                    case 3:
                        heroi = new Heroi(nomeHeroi, 250, 20, classe: TipoClasse.Arqueiro);
                        break;
                    default:
                        break;
                }
            } while (resultado != 1 && resultado != 2 && resultado != 3);
            Monstro monstro = new Monstro("Bruxa", 200, 20);

            while (heroi.PontosDeVida > 0 && monstro.PontosDeVida > 0)
            {
                Console.WriteLine($"Vida do heroi: {heroi.PontosDeVida}");
                Console.WriteLine($"Vida do Monstro: {monstro.PontosDeVida}");

                Console.WriteLine("Escolha entre:");
                Console.WriteLine("1-Atacar");
                Console.WriteLine("2-Usar Poção");
                int escolhaDoJogador;
                int.TryParse(Console.ReadLine(), out escolhaDoJogador);
                switch (escolhaDoJogador)
                {
                    case 1:
                        heroi.Atacar(monstro); break;

                    case 2:
                        heroi.UsarPocao(monstro); break;

                    default:
                        break;
                }

                if (monstro.PontosDeVida > 0)
                {
                    monstro.Atacar(heroi);
                }
            }
            Console.WriteLine("FIM DA BATALHA!");

            if (heroi.PontosDeVida <= 0)
                Console.WriteLine($"{heroi.Nome} foi derrotado!");
            else
                Console.WriteLine($"{monstro.Nome} foi derrotada!");

        }
    }
}