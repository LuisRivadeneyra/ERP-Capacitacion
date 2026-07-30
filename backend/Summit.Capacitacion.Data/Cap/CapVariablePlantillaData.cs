using Npgsql;
using Summit.Capacitacion.Data.Helpers;
using Summit.Capacitacion.Entities.Cap;

public class CapVariablePlantillaData
{
    public List<CapVariablePlantilla> ObtenerLista()
    {
        var lista = new List<CapVariablePlantilla>();

        using var cnn = HelpData.GetConnection();
        cnn.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM luis_rivadeneyra.cap_variable_plantilla WHERE flag_activo = TRUE", cnn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new CapVariablePlantilla
            {
                IdVariable = Convert.ToInt32(reader["id_variable"]),
                Nombre = reader["nombre"].ToString(),
                Codigo = reader["codigo"].ToString(),
                Categoria = reader["categoria"].ToString(),
                FlagActivo = Convert.ToBoolean(reader["flag_activo"])
            });
        }

        return lista;
    }
}
