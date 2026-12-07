using BLAZAM.Logger;
using DuoUniversal;
using Microsoft.EntityFrameworkCore;

namespace BLAZAM.Services.Duo
{
    public interface IDuoClientProvider
    {
        Client GetDuoClient(string callbackUri);
        Task<bool> DoHealthCheckAsync();
        Task<bool> VerifyCallback(string callbackUri, string username, SecureString code);
    }
    public class DuoClientProvider : IDuoClientProvider
    {
        public IAppDatabaseFactory DbFactory { get; private set; }


        private string ClientId { get; set; }
        private SecureString ClientSecret { get; set; }
        private string ApiHost { get; set; }
        private string RedirectUri { get; set; }

        public DuoClientProvider(IAppDatabaseFactory factory)
        {
            DbFactory = factory;
        }
        public async Task<bool> DoHealthCheckAsync()
        {
            using (var context = await DbFactory.CreateDbContextAsync())
            {
                var auth = await context.AuthenticationSettings.FirstOrDefaultAsync();
                if (auth != null)
                {

                    ClientId = auth.DuoClientId;
                    ClientSecret = await auth.DuoClientSecret.DecryptAsync();
                    ApiHost = auth.DuoApiHost;
                    RedirectUri = "blank";

                }
            }
            if (ClientId.IsNullOrWhiteSpace())
            {
                throw new DuoException("A 'Client ID' configuration value is required in the appsettings file.");
            }
            if (ClientSecret == null || ClientSecret.FromSecureString().IsNullOrWhiteSpace())
            {
                throw new DuoException("A 'Client Secret' configuration value is required in the appsettings file.");
            }
            if (ApiHost.IsNullOrWhiteSpace())
            {
                throw new DuoException("An 'Api Host' configuration value is required in the appsettings file.");
            }
            var client = new ClientBuilder(ClientId, ClientSecret.FromSecureString(), ApiHost, RedirectUri).Build();
            return await client.DoHealthCheck();
        }
        public Client GetDuoClient(string callbackUri)
        {
            using (var context = DbFactory.CreateDbContext())
            {
                var auth = context.AuthenticationSettings.FirstOrDefault();
                if (auth != null)
                {

                    ClientId = auth.DuoClientId;
                    ClientSecret = auth.DuoClientSecret?.Decrypt();
                    ApiHost = auth.DuoApiHost;
                    RedirectUri = callbackUri;

                }
            }
            if (ClientId.IsNullOrWhiteSpace())
            {
                throw new DuoException("A 'Client ID' configuration value is required in the appsettings file.");
            }
            if (ClientSecret?.FromSecureString().IsNullOrWhiteSpace() == true)
            {
                throw new DuoException("A 'Client Secret' configuration value is required in the appsettings file.");
            }
            if (ApiHost.IsNullOrWhiteSpace())
            {
                throw new DuoException("An 'Api Host' configuration value is required in the appsettings file.");
            }
            if (RedirectUri.IsNullOrWhiteSpace())
            {
                throw new DuoException("A 'Redirect URI' configuration value is required in the appsettings file.");
            }

            return new ClientBuilder(ClientId, ClientSecret.FromSecureString(), ApiHost, RedirectUri).Build();
        }
        public async Task<bool> VerifyCallback(string callbackUri, string username, SecureString code)
        {
            Client duoClient = GetDuoClient(callbackUri);

            // Get a summary of the authentication from Duo.  This will trigger an exception if the username does not match.
            try
            {
                IdToken token = await duoClient.ExchangeAuthorizationCodeFor2faResult(code.FromSecureString(), username);
                if (token.AuthResult.Result.Equals("allow", StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Loggers.SystemLogger.Warning(ex, "Error attempting to perform Duo MFA");
            }
            return false;
        }
    }
}

