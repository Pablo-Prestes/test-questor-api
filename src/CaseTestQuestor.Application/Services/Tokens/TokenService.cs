using System.Security.Cryptography;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Application.Settings;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;

namespace CaseTestQuestor.Application.Services.Tokens;

public class TokenService : ITokenService
{
    private readonly ITokenAcessoRepository _tokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TokenSettings _tokenSettings;

    public TokenService(
        ITokenAcessoRepository tokenRepository,
        IUnitOfWork unitOfWork,
        TokenSettings tokenSettings)
    {
        _tokenRepository = tokenRepository;
        _unitOfWork = unitOfWork;
        _tokenSettings = tokenSettings;
    }

    public async Task<ResponseTokenJson> Generate()
    {
        // Invalida o anterior: ao gerar um novo, o último deixa de existir.
        await _tokenRepository.RemoveExisting();

        DateTime now = DateTime.UtcNow;
        TokenAcesso token = new()
        {
            Token = GenerateValue(),
            CriadoEmUtc = now,
            ExpiraEmUtc = now.AddMinutes(_tokenSettings.ExpirationMinutes)
        };

        await _tokenRepository.Add(token);
        await _unitOfWork.Commit();

        return new ResponseTokenJson
        {
            Token = token.Token,
            ExpiraEmUtc = token.ExpiraEmUtc
        };
    }

    public async Task Validate(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidTokenException("Token de acesso não informado.");

        TokenAcesso? current = await _tokenRepository.GetByToken(token);

        if (current is null)
            throw new InvalidTokenException("Token de acesso inválido.");

        if (current.EstaExpirado(DateTime.UtcNow))
            throw new InvalidTokenException("Token de acesso expirado.");
    }

    private static string GenerateValue()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToHexString(bytes); // 64 chars, opaco (não é JWT)
    }
}
