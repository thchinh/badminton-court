namespace BadmintonCourt.Contracts.Interfaces;

public interface IApiEndpoint
{
    RouteHandlerBuilder MapEndpoint(WebApplication application);
}
