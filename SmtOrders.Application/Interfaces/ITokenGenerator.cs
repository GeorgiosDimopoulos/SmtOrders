using SmtOrders.Application.DTOs;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Application.Interfaces;

public interface ITokenGenerator
{
    TokenDto Generate(User user);
}
