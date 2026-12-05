using BLAZAM.Common.Data.Database;
using BLAZAM.Logger;

namespace BLAZAM.Database.Context
{
    public class UserDatabaseFactory : IUserDatabaseFactory, IDisposable
    {
        private readonly IAppDatabaseFactory _appDatabaseFactory;

        public UserDatabaseFactory(IAppDatabaseFactory appDatabaseFactory)
        {
            _appDatabaseFactory = appDatabaseFactory;
        }
        private static readonly object _contextListLock = new();
        public DatabaseType DatabaseType => _appDatabaseFactory.DatabaseType;

        public bool ApplyDatabaseMigrations(bool force = false) => _appDatabaseFactory.ApplyDatabaseMigrations(force);

        public Task<bool> ApplyDatabaseMigrationsAsync(bool force = false) => _appDatabaseFactory.ApplyDatabaseMigrationsAsync(force);

        private List<IDatabaseContext> _userContexts = [];

        public IDatabaseContext CreateDbContext()
        {
            var ctx = _appDatabaseFactory.CreateDbContext();
            lock (_contextListLock)
            {
                _userContexts.Add(ctx);
            }

            return ctx;
        }

        public async Task<IDatabaseContext> CreateDbContextAsync()
        {
            var ctx = await _appDatabaseFactory.CreateDbContextAsync();
            lock (_contextListLock)
            {
                _userContexts.Add(ctx);
            }
            return ctx;
        }

        public void Dispose()
        {
            lock (_contextListLock)
            {
                while (_userContexts.Count > 0)
                {
                    try
                    {
                        _userContexts[0].Dispose();
                        
                    }
                    catch (Exception ex)
                    {
                        Loggers.DatabaseLogger.Error(ex,"Error disposing user scoped database context while disposing factory");

                    }
                    finally
                    {
                        _userContexts.RemoveAt(0);
                    }
                }
            }
        }
    }
}
