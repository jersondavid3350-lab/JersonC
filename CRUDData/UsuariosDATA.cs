using Microsoft.Extensions.Options;
using System.Data.SqlClient;
using System.Data;


namespace CRUDData.Modelo
{
    public class UsuariosDATA
    {
        private readonly ConnectionStrings conexiones;

        public UsuariosDATA(IOptions<ConnectionStrings> options)
        {
            conexiones = options.Value;
        }
     
        public async Task<List<Usuario>> Consultar()
        {
            List<Usuario> lista = new List<Usuario>();
            using (var conexion = new SqlConnection(conexiones.CadenaSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_Usuario_CRUD", conexion);
                cmd.Parameters.AddWithValue("@Accion", "SELECT");
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = reader["Nombre"].ToString(),
                            FechaNacimiento = reader["FechaNacimiento"].ToString(),
                            Sexo = reader["Sexo"].ToString()

                        });
                    }


                }
            }
            return lista;
        }

        public async Task<bool> Agregar(Usuario objeto)
        {
            bool respuesta = true;
            using (var conexion = new SqlConnection(conexiones.CadenaSQL))
            {                
                SqlCommand cmd = new SqlCommand("sp_Usuario_CRUD", conexion);
                cmd.Parameters.AddWithValue("@Accion", "INSERT");
                cmd.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                cmd.Parameters.AddWithValue("@FechaNacimiento", objeto.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Sexo", objeto.Sexo);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await conexion.OpenAsync();
                    int filasAfectadas = await cmd.ExecuteNonQueryAsync();                    
                    if (filasAfectadas > 0 || filasAfectadas == -1)
                    {
                        respuesta = true;
                    }

                }
                catch
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public async Task<bool> Modificar(Usuario objeto)
        {
            bool respuesta = true;
            using (var conexion = new SqlConnection(conexiones.CadenaSQL))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuario_CRUD", conexion);
                cmd.Parameters.AddWithValue("@Accion", "UPDATE");
                cmd.Parameters.AddWithValue("@Id", objeto.Id);
                cmd.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                cmd.Parameters.AddWithValue("@FechaNacimiento", objeto.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Sexo", objeto.Sexo);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await conexion.OpenAsync();
                    respuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;

                }
                catch
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public async Task<bool> Eliminar(int id)
        {
            bool respuesta = true;
            using (var conexion = new SqlConnection(conexiones.CadenaSQL))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuario_CRUD", conexion);
                cmd.Parameters.AddWithValue("@Accion", "DELETE");
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await conexion.OpenAsync();
                    respuesta = await cmd.ExecuteNonQueryAsync() > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al eliminar: " + ex.Message); // TEMPORAL para ver el error
                    throw; // Esto lanza el error y te lo muestra en la web
                }
            }
            return respuesta;
        }


    }
}
