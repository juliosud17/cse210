public class Ciclismo : Atividade
{
    private double _velocidade;

    public Ciclismo(string data, int duracao, double velocidade)
        : base(data, duracao, "Ciclismo")
    {
        _velocidade = velocidade;
    }

    public override double ObterDistancia()
    {
        return ObterVelocidade() * ObterDuracao() / 60;
    }

    public override double ObterVelocidade()
    {
        return _velocidade;
    }

    public override double ObterRitmo()
    {
        return 60 / ObterVelocidade();
    }
}
