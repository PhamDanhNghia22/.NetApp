using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

public class BaseController : ControllerBase
{
    Provider? provider;
    protected Provider Provider => provider ??= HttpContext.RequestServices.GetRequiredService<Provider>();

}