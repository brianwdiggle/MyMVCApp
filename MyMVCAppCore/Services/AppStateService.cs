using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MyMVCApp.Model;

namespace MVCAppCore.Services
{
    public interface IAppStateService
    {
        string DataTierTarget { get; set; }
        string UsageLocation { get; set; }
        string ConnectionString { get; }
    }

    public class AppStateService : IAppStateService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public AppStateService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        public string DataTierTarget
        {
            get => Session?.GetString("DataTierTarget") ?? WalkingConstants.LIVE_DB_TIER;
            set => Session?.SetString("DataTierTarget", value);
        }

        public string UsageLocation
        {
            get => Session?.GetString("UsageLocation") ?? _configuration["AppSettings:UsageLocation"] ?? "Local";
            set => Session?.SetString("UsageLocation", value);
        }

        public string ConnectionString
        {
            get
            {
                return _configuration.GetConnectionString(DataTierTarget)
                    ?? _configuration.GetConnectionString("WalkingDB")
                    ?? throw new InvalidOperationException($"Connection string '{DataTierTarget}' not found.");
            }
        }

    }
}
