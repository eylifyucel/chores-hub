using ChoresHub.Application.Interfaces;
using ChoresHub.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace ChoresHub.Infrastructure.Services
{
    public sealed class ClientAppInfo : IClientAppInfo
    {
        private readonly ClientAppSettings _settings;
        public ClientAppInfo(IOptions<ClientAppSettings> options) => _settings = options.Value;
        public string BaseUrl => _settings.BaseUrl;
    }
}
