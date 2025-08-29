namespace Application.ServiceResult;

public class ServiceResult<T>
{
    public bool Sucesso { get; set; }
    public string? Mensagem { get; set; }
    public T? Objeto { get; set; }

    public static ServiceResult<T> Ok(T objeto, string mensagem = null)
    => new() { Sucesso = true, Objeto = objeto, Mensagem = mensagem };

    public static ServiceResult<T> Fail(String mensagem)
    => new() { Sucesso = false, Mensagem = mensagem };
}

