using Microsoft.Data.SqlClient;

namespace Data;

public static class DbConfig
{
    // Actualiza la cadena de conexión con tu servidor, base de datos y credenciales
    // Nota: Para entornos reales, mueve estas credenciales a configuración segura.
    public static readonly string ConnectionString =
        "Server=DESKTOP-DSHRM1B;Database=INVOICESDBA;User ID=kenny123;Password=kenny123;TrustServerCertificate=true;";

    // Método de ayuda opcional para validar la conexión.
    public static void TestConnection()
    {
        using var conn = new SqlConnection(ConnectionString);
        conn.Open();
    }
}
