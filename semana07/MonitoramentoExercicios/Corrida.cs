public class Corrida : Atividade
{
    private double _distancia;

    public Corrida(string data, int duracao, double distancia)
        : base(data, duracao, "Corrida")
    {
        _distancia = distancia;
    }

    public override double ObterDistancia()
    {
        return _distancia;
    }

    public override double ObterVelocidade()
    {
        return (ObterDistancia() / ObterDuracao()) * 60;
    }

    public override double ObterRitmo()
    {
        return ObterDuracao() / ObterDistancia();
    }
}
