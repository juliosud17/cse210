public abstract class Atividade
{
    private string _data;
    private int _duracao;
    private string _nome;

    public Atividade(string data, int duracao, string nome)
    {
        _data = data;
        _duracao = duracao;
        _nome = nome;
    }

    protected int ObterDuracao()
    {
        return _duracao;
    }

    public abstract double ObterDistancia();
    public abstract double ObterVelocidade();
    public abstract double ObterRitmo();

    public string ObterResumo()
    {
        return $"{_data} {_nome} ({_duracao} min): Distância {ObterDistancia():F1} km, Velocidade: {ObterVelocidade():F1} km/h, Ritmo: {ObterRitmo():F2} min por km";
    }
}
