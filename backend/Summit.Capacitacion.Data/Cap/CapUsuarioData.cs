using Npgsql;
using NpgsqlTypes;
using Summit.Capacitacion.Entities.Cap;
using Summit.Capacitacion.Entities.Dtos.Cap;
using Summit.Capacitacion.Data.Helpers;
using Summit.Capacitacion.Entities.Dtos.Common;
namespace Summit.Capacitacion.Data.Cap;

public class CapUsuarioData
{
    
    // Para listar usuarios desde la api
    
    public List<CapUsuario> ObtenerLista(int idusuario, string filtro)
    {
        var lista = new List<CapUsuario>();

        using var cnn = HelpData.GetConnection();
        cnn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT * FROM luis_rivadeneyra.cap_man_usuario_lis(@p_idusuario, @p_filtro)", cnn);

        cmd.Parameters.AddWithValue("p_idusuario", idusuario);
        cmd.Parameters.AddWithValue("p_filtro", filtro ?? "");

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new CapUsuario
            {
                IdUsuario = Convert.ToInt32(reader["id_usuario"]),
                Codigo = reader["codigo"].ToString(),
                Nombres = reader["nombres"].ToString(),
                Apellidos = reader["apellidos"].ToString(),
                Email = reader["email"].ToString(),
                Telefono = reader["telefono"].ToString(),
                Cargo = reader["cargo"].ToString(),
                FlagActivo = Convert.ToBoolean(reader["flag_activo"]),
                AudFechaReg = reader["aud_fecha_reg"] as DateTime?
            });
        }

        return lista;
    }

    
    // Para Registrar un nuevo usuario desde la api
    
    public ReturnValue Registrar(CapUsuario item)
    {
        var result = new ReturnValue();

        using var cnn = HelpData.GetConnection();
        cnn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT * FROM luis_rivadeneyra.cap_man_usuario_ins(" +
            "@p_codigo, @p_nombres, @p_apellidos, @p_email, @p_telefono, @p_cargo, @p_aud_usuario)", cnn);

        cmd.Parameters.AddWithValue("p_codigo", item.Codigo ?? "");
        cmd.Parameters.AddWithValue("p_nombres", item.Nombres ?? "");
        cmd.Parameters.AddWithValue("p_apellidos", item.Apellidos ?? "");
        cmd.Parameters.AddWithValue("p_email", item.Email ?? "");
        cmd.Parameters.AddWithValue("p_telefono", item.Telefono ?? "");
        cmd.Parameters.AddWithValue("p_cargo", item.Cargo ?? "");
        cmd.Parameters.AddWithValue("p_aud_usuario", item.AudUsuarioReg);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            result.Success = Convert.ToBoolean(reader["p_success"]);
            result.Message = reader["p_message"]?.ToString();
            result.Code = reader["p_code"]?.ToString();
        }

        return result;
    }

    
    // Para actualizar un usuario de la bd desde la api
   
    public ReturnValue Actualizar(CapUsuario item)
    {
        var result = new ReturnValue();

        using var cnn = HelpData.GetConnection();
        cnn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT * FROM luis_rivadeneyra.cap_man_usuario_upd(" +
            "@p_idusuario, @p_codigo, @p_nombres, @p_apellidos, @p_email, @p_telefono, @p_cargo, @p_aud_usuario)", cnn);

        cmd.Parameters.AddWithValue("p_idusuario", item.IdUsuario);
        cmd.Parameters.AddWithValue("p_codigo", item.Codigo ?? "");
        cmd.Parameters.AddWithValue("p_nombres", item.Nombres ?? "");
        cmd.Parameters.AddWithValue("p_apellidos", item.Apellidos ?? "");
        cmd.Parameters.AddWithValue("p_email", item.Email ?? "");
        cmd.Parameters.AddWithValue("p_telefono", item.Telefono ?? "");
        cmd.Parameters.AddWithValue("p_cargo", item.Cargo ?? "");
        cmd.Parameters.AddWithValue("p_aud_usuario", item.AudUsuarioMod);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            result.Success = Convert.ToBoolean(reader["p_success"]);
            result.Message = reader["p_message"]?.ToString();
        }

        return result;
    }

    
    // Para eliminar usuarios de bd desde la api
    
    public ReturnValue Eliminar(int idusuario, int audUsuario)
    {
        var result = new ReturnValue();

        using var cnn = HelpData.GetConnection();
        cnn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT * FROM luis_rivadeneyra.cap_man_usuario_del(@p_idusuario, @p_aud_usuario)", cnn);

        cmd.Parameters.AddWithValue("p_idusuario", idusuario);
        cmd.Parameters.AddWithValue("p_aud_usuario", audUsuario);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            result.Success = Convert.ToBoolean(reader["p_success"]);
            result.Message = reader["p_message"]?.ToString();
        }

        return result;
    }
}