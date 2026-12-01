public class Tarefa
{
    private string _nomeEstudante;
    private string _topico;

    public Tarefa(string nomeEstudante, string topico)
    {
        _nomeEstudante = nomeEstudante;
        _topico = topico;
    }

    public string ObterResumo()
    {
        string resumo = $"{_nomeEstudante} - {_topico}";
        return resumo;
    }
    public string ObterNomeEstudante()
    {
        return _nomeEstudante;
    }
}