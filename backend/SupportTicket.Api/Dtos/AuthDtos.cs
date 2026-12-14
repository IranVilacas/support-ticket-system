using System.ComponentModel.DataAnnotations;

namespace SupportTicket.Api.Dtos;

public record LoginRequest(
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    string Email,

    [Required(ErrorMessage = "Informe a senha.")]
    string Password);

public record LoginResponse(string Token, string Name, string Email, string Role);
