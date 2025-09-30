
namespace desafio_modulo2;

public class Heroi : Entidade
{
    public int Forca { get; set; }
    public TipoClasse Classe { get; set; }

    public override void Atacar(ICombate alvo)
    {
        switch (Classe)
        {
            case TipoClasse.Guerreiro:
                Console.WriteLine($"{Nome} atacou.");
                break;
            case TipoClasse.Mago:
                Console.WriteLine($"{Nome} atacou.");
                break;
            case TipoClasse.Arqueiro:
                Console.WriteLine($"{Nome} atacou.");
                break;
            default:
                break;
        }

        alvo.ReceberDano(Forca);
    }



    public void UsarPocao(Monstro monstro)
    {
        PontosDeVida += 30;
    }

    public void UsarPocao(int pontosDeCura)
    {
        PontosDeVida += pontosDeCura;
    }

    public Heroi(string nome, int pontosDeVida, int forca, TipoClasse classe)
    {
        Forca = forca;
        Classe = classe;
        Nome = nome;
        PontosDeVida = pontosDeVida;
    }
}