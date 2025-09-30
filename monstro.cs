namespace desafio_modulo2;

public class Monstro : Entidade
{
    public Monstro(string nome, int pontosDeVida, int danoBase)
    {
        DanoBase = danoBase;
        Nome = nome;
        PontosDeVida = pontosDeVida;
    }

    public int DanoBase;

    public override void Atacar(ICombate alvo)
    {
        alvo.ReceberDano(DanoBase);
    }


}