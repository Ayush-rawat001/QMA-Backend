// Legacy SQL Server helper - no longer used (EF Core + Npgsql handles connections).
// Retained as a placeholder to avoid breaking any future raw-query needs.
namespace QuantityMeasurementAppRepositoryLayer.Utils
{
    public static class DbConnectionFactory
    {
        // Connection string is now managed via appsettings.json / environment variables
        // and injected through UserDbContext (Npgsql).
    }
}
