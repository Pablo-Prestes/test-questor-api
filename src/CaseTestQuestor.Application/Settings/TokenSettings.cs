namespace CaseTestQuestor.Application.Settings;

/// <summary>Configuração do token de acesso (lida do appsettings na camada de API).</summary>
public class TokenSettings
{
    public int ExpirationMinutes { get; set; }
}
