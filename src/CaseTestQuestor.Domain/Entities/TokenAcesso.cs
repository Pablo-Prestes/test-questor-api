namespace CaseTestQuestor.Domain.Entities;

/// <summary>
/// Token de acesso de integração. Só existe UM válido por vez:
/// gerar um novo remove o anterior. Também expira por tempo.
/// </summary>
public class TokenAcesso : EntityBase
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEmUtc { get; set; }
    public DateTime CriadoEmUtc { get; set; }

    public bool EstaExpirado(DateTime referenceUtc) => referenceUtc >= ExpiraEmUtc;
}
