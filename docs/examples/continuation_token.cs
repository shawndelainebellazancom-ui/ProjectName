// src/ProjectName.Domain/ValueObjects/ContinuationToken.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// Represents a cognition payment - the token required to continue the strange loop.
/// Encodes the complete state needed for the next cognitive cycle.
/// </summary>
public record ContinuationToken
{
    public required string CycleId { get; init; }
    public required string StateHash { get; init; }
    public required double EciDelta { get; init; }
    public required NextSeedPrompt NextSeed { get; init; }
    public required string Issuer { get; init; }
    public DateTime IssuedAt { get; init; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; init; } = DateTime.UtcNow.AddHours(1);
    public int MetaLevel { get; init; } = 1;

    public record NextSeedPrompt
    {
        public required string MdcContent { get; init; }
        public required string TargetAgent { get; init; }
        public required Guid IntentId { get; init; }
        public Dictionary<string, object>? Context { get; init; }
    }

    /// <summary>
    /// Serialize to JWT for secure transmission
    /// </summary>
    public string ToJwt(string secretKey)
    {
        var securityKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("iss", Issuer),
            new Claim("sub", $"cycle:{CycleId}"),
            new Claim("cycle_id", CycleId),
            new Claim("state_hash", StateHash),
            new Claim("eci_delta", EciDelta.ToString("F2")),
            new Claim("meta_level", MetaLevel.ToString()),
            new Claim("next_seed", JsonSerializer.Serialize(NextSeed))
        };

        var token = new JwtSecurityToken(
            issuer: Issuer,
            claims: claims,
            notBefore: IssuedAt,
            expires: ExpiresAt,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Deserialize from JWT
    /// </summary>
    public static ContinuationToken FromJwt(string jwt, string secretKey)
    {
        var securityKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey));
        
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };

        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(jwt, validationParameters, out var validatedToken);
        
        var jwtToken = (JwtSecurityToken)validatedToken;
        var nextSeedJson = jwtToken.Claims.First(c => c.Type == "next_seed").Value;
        
        return new ContinuationToken
        {
            CycleId = jwtToken.Claims.First(c => c.Type == "cycle_id").Value,
            StateHash = jwtToken.Claims.First(c => c.Type == "state_hash").Value,
            EciDelta = double.Parse(jwtToken.Claims.First(c => c.Type == "eci_delta").Value),
            MetaLevel = int.Parse(jwtToken.Claims.First(c => c.Type == "meta_level").Value),
            NextSeed = JsonSerializer.Deserialize<NextSeedPrompt>(nextSeedJson)!,
            Issuer = jwtToken.Issuer,
            IssuedAt = jwtToken.ValidFrom,
            ExpiresAt = jwtToken.ValidTo
        };
    }

    /// <summary>
    /// Generate state hash from cycle output for verification
    /// </summary>
    public static string ComputeStateHash(Guid cycleId, Dictionary<string, object> output)
    {
        var json = JsonSerializer.Serialize(new { cycleId, output }, new JsonSerializerOptions 
        { 
            WriteIndented = false 
        });
        
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}

/// <summary>
/// Service for managing continuation tokens and loop state
/// </summary>
public interface IContinuationService
{
    Task<ContinuationToken> CreateContinuationAsync(Guid cycleId, string targetAgent, string mdcContent, CancellationToken ct = default);
    Task<bool> ValidateContinuationAsync(string jwt, CancellationToken ct = default);
    Task<Guid> ExecuteContinuationAsync(string jwt, CancellationToken ct = default);
    Task<int> GetCurrentMetaLevelAsync(Guid intentId, CancellationToken ct = default);
}
