using SmtOrders.Application.DTOs;

namespace SmtOrders.Application.Interfaces;

public interface ITokenGenerator
{
    TokenDto Generate(string username);
}
