using Npgsql;
using Summit.Capacitacion.Data.Helpers;
using Summit.Capacitacion.Entities.Cap;
using Summit.Capacitacion.Entities.Dtos.Common;

namespace Summit.Capacitacion.Data.Cap
{
    public class CapPlantillaData
    {
        public List<CapPlantilla> ObtenerLista()
        {
            var lista = new List<CapPlantilla>();

            using var cnn = HelpData.GetConnection();
            cnn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT * FROM luis_rivadeneyra.cap_plantilla WHERE flag_activo = TRUE ORDER BY id_plantilla ASC", cnn);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new CapPlantilla
                {
                    IdPlantilla = Convert.ToInt32(reader["id_plantilla"]),
                    Nombre = reader["nombre"]?.ToString(),
                    Tipo = reader["tipo"]?.ToString(),
                    Asunto = reader["asunto"]?.ToString(),
                    Contenido = reader["contenido"]?.ToString(),
                    Idioma = reader["idioma"]?.ToString(),
                    FlagPago = Convert.ToBoolean(reader["flag_pago"]),
                    FlagActivo = Convert.ToBoolean(reader["flag_activo"])
                });
            }

            return lista;
        }

        public CapPlantilla ObtenerItem(int id)
        {
            var item = new CapPlantilla();

            using var cnn = HelpData.GetConnection();
            cnn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT * FROM luis_rivadeneyra.cap_plantilla WHERE id_plantilla = @id", cnn);

            cmd.Parameters.AddWithValue("id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                item.IdPlantilla = Convert.ToInt32(reader["id_plantilla"]);
                item.Nombre = reader["nombre"]?.ToString();
                item.Tipo = reader["tipo"]?.ToString();
                item.Asunto = reader["asunto"]?.ToString();
                item.Contenido = reader["contenido"]?.ToString();
                item.Idioma = reader["idioma"]?.ToString();
                item.FlagPago = Convert.ToBoolean(reader["flag_pago"]);
                item.FlagActivo = Convert.ToBoolean(reader["flag_activo"]);
            }

            return item;
        }

        public ReturnValue Registrar(CapPlantilla item)
        {
            var result = new ReturnValue();

            using var cnn = HelpData.GetConnection();
            cnn.Open();

            using var cmd = new NpgsqlCommand(@"
                INSERT INTO luis_rivadeneyra.cap_plantilla
                (nombre, tipo, asunto, contenido, idioma, flag_pago, flag_activo)
                VALUES
                (@nombre, @tipo, @asunto, @contenido, @idioma, @flagPago, @flagActivo)", cnn);

            cmd.Parameters.AddWithValue("nombre", item.Nombre ?? "");
            cmd.Parameters.AddWithValue("tipo", item.Tipo ?? "");
            cmd.Parameters.AddWithValue("asunto", item.Asunto ?? "");
            cmd.Parameters.AddWithValue("contenido", item.Contenido ?? "");
            cmd.Parameters.AddWithValue("idioma", item.Idioma ?? "ES");
            cmd.Parameters.AddWithValue("flagPago", item.FlagPago);
            cmd.Parameters.AddWithValue("flagActivo", item.FlagActivo);

            var rows = cmd.ExecuteNonQuery();

            result.Success = rows > 0;
            result.Message = rows > 0 ? "Plantilla registrada correctamente" : "No se pudo registrar";

            return result;
        }

        public ReturnValue Actualizar(CapPlantilla item)
        {
            var result = new ReturnValue();

            using var cnn = HelpData.GetConnection();
            cnn.Open();

            using var cmd = new NpgsqlCommand(@"
                UPDATE luis_rivadeneyra.cap_plantilla
                SET nombre = @nombre,
                    tipo = @tipo,
                    asunto = @asunto,
                    contenido = @contenido,
                    idioma = @idioma,
                    flag_pago = @flagPago,
                    flag_activo = @flagActivo
                WHERE id_plantilla = @id", cnn);

            cmd.Parameters.AddWithValue("id", item.IdPlantilla);
            cmd.Parameters.AddWithValue("nombre", item.Nombre ?? "");
            cmd.Parameters.AddWithValue("tipo", item.Tipo ?? "");
            cmd.Parameters.AddWithValue("asunto", item.Asunto ?? "");
            cmd.Parameters.AddWithValue("contenido", item.Contenido ?? "");
            cmd.Parameters.AddWithValue("idioma", item.Idioma ?? "ES");
            cmd.Parameters.AddWithValue("flagPago", item.FlagPago);
            cmd.Parameters.AddWithValue("flagActivo", item.FlagActivo);

            var rows = cmd.ExecuteNonQuery();

            result.Success = rows > 0;
            result.Message = rows > 0 ? "Plantilla actualizada correctamente" : "No se pudo actualizar";

            return result;
        }

        public ReturnValue Eliminar(int id)
        {
            var result = new ReturnValue();

            using var cnn = HelpData.GetConnection();
            cnn.Open();

            using var cmd = new NpgsqlCommand(@"
        UPDATE luis_rivadeneyra.cap_plantilla
        SET flag_activo = FALSE
        WHERE id_plantilla = @id", cnn);

            cmd.Parameters.AddWithValue("id", id);

            var rows = cmd.ExecuteNonQuery();

            result.Success = rows > 0;
            result.Message = rows > 0
                ? "Plantilla eliminada correctamente"
                : "No se pudo eliminar la plantilla";

            return result;
        }
    }
}