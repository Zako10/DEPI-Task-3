namespace BookStore.DataLayer.Data;

public static class ConnectionStringProvider
{
    private const string EnvironmentVariableName = "BOOKSTORE_CONNECTION_STRING";

    public static string GetConnectionString()
    {
        return Environment.GetEnvironmentVariable(EnvironmentVariableName)
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=BookStoreDataLayer;Trusted_Connection=True;TrustServerCertificate=True";
    }
}
