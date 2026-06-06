using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Application.Services.Tokens;
using CaseTestQuestor.Application.Settings;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace CaseTestQuestor.UnitTests.Application;

public class TokenServiceTests
{
    private readonly Mock<ITokenAcessoRepository> _tokenRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly TokenService _service;

    public TokenServiceTests()
    {
        _service = new TokenService(
            _tokenRepository.Object,
            _unitOfWork.Object,
            new TokenSettings { ExpirationMinutes = 60 });
    }

    [Fact]
    public async Task Generate_should_invalidate_previous_and_persist_new()
    {
        _tokenRepository.Setup(r => r.RemoveExisting()).Returns(Task.CompletedTask);
        _tokenRepository.Setup(r => r.Add(It.IsAny<TokenAcesso>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.Commit()).Returns(Task.CompletedTask);

        ResponseTokenJson result = await _service.Generate();

        result.Token.Should().NotBeNullOrWhiteSpace();
        result.ExpiraEmUtc.Should().BeAfter(DateTime.UtcNow);

        // order matters: remove the previous one BEFORE adding the new one
        _tokenRepository.Verify(r => r.RemoveExisting(), Times.Once);
        _tokenRepository.Verify(r => r.Add(It.IsAny<TokenAcesso>()), Times.Once);
        _unitOfWork.Verify(u => u.Commit(), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_should_throw_when_token_missing(string? token)
    {
        Func<Task> act = async () => await _service.Validate(token);

        (await act.Should().ThrowAsync<InvalidTokenException>())
            .Which.ErrorCode.Should().Be("INVALID_TOKEN");
    }

    [Fact]
    public async Task Validate_should_throw_when_token_not_found()
    {
        _tokenRepository.Setup(r => r.GetByToken("missing")).ReturnsAsync((TokenAcesso?)null);

        Func<Task> act = async () => await _service.Validate("missing");

        await act.Should().ThrowAsync<InvalidTokenException>();
    }

    [Fact]
    public async Task Validate_should_throw_when_token_expired()
    {
        TokenAcesso expired = new()
        {
            Token = "expired",
            ExpiraEmUtc = DateTime.UtcNow.AddMinutes(-1)
        };
        _tokenRepository.Setup(r => r.GetByToken("expired")).ReturnsAsync(expired);

        Func<Task> act = async () => await _service.Validate("expired");

        await act.Should().ThrowAsync<InvalidTokenException>();
    }

    [Fact]
    public async Task Validate_should_pass_when_token_valid()
    {
        TokenAcesso valid = new()
        {
            Token = "valid",
            ExpiraEmUtc = DateTime.UtcNow.AddMinutes(10)
        };
        _tokenRepository.Setup(r => r.GetByToken("valid")).ReturnsAsync(valid);

        Func<Task> act = async () => await _service.Validate("valid");

        await act.Should().NotThrowAsync();
    }
}
