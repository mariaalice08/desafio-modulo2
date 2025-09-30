namespace desafio_modulo2;

public abstract class Entidade : ICombate
{
    public string Nome { get; protected set; }
    public int PontosDeVida { get; protected set; }

    public void ReceberDano(int dano)
    {
        PontosDeVida = PontosDeVida - dano;

        if (PontosDeVida < 0)
        {
            PontosDeVida = 0;
        }

        Console.WriteLine($"Dano recebido: {dano}");
    }

    public abstract void Atacar(ICombate alvo);
}