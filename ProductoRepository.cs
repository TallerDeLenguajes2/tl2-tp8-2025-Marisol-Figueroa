
using ClaseMVC.Models;
using Microsoft.Data.Sqlite;

public class ProductoRepository
{
    private string cadenaConexion = "Data Source = Db/Tienda.db";

    public List<Producto> GetAll()
    {
        string query = "SELECT * FROM productos";
        List<Producto> productos = [];
        using var conecction = new SqliteConnection(cadenaConexion);
        conecction.Open();

        var command = new SqliteCommand(query, conecction);

        using (SqliteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var producto = new Producto
                {
                    Id = Convert.ToInt32(reader["idProducto"]),
                    Descripcion = reader["Descripcion"].ToString(),
                    Precio = Convert.ToInt32(reader["Precio"])
                };
                productos.Add(producto);
            }
        }
        conecction.Close();
        return productos;
    }

    public Producto GetProduct(int id)
    {
        string query = "SELECT * FROM productos WHERE idProducto = @id";
        Producto product = null;
        using var conecction = new SqliteConnection(cadenaConexion);
        conecction.Open();

        var command = new SqliteCommand(query, conecction);
        command.Parameters.Add(new SqliteParameter("@id", id));
        using (SqliteDataReader reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                product = new Producto
                {
                    Id = Convert.ToInt32(reader["idProducto"]),
                    Descripcion = reader["Descripcion"].ToString(),
                    Precio = Convert.ToInt32(reader["Precio"])
                };
            }
        }
        conecction.Close();
        return product;
    }

    public int Create(Producto producto)
    {
        string query = "INSERT INTO productos(Descripcion, Precio) VALUES(@descripcion, @precio)";
        using var conecction = new SqliteConnection(cadenaConexion);
        conecction.Open();

        var command = new SqliteCommand(query, conecction);
        command.Parameters.Add(new SqliteParameter("@descripcion", producto.Descripcion));
        command.Parameters.Add(new SqliteParameter("@precio", producto.Precio));
        int filas = command.ExecuteNonQuery();
        conecction.Close();
        return filas;
    }

    public int Update(Producto producto)
    {
        string query = "UPDATE productos SET Descripcion = @descripcion, Precio = @precio WHERE idProducto = @id";
        using var conecction = new SqliteConnection(cadenaConexion);
        conecction.Open();

        var command = new SqliteCommand(query, conecction);
        command.Parameters.Add(new SqliteParameter("@id", producto.Id));
        command.Parameters.Add(new SqliteParameter("@descripcion", producto.Descripcion));
        command.Parameters.Add(new SqliteParameter("@precio", producto.Precio));
        int filas = command.ExecuteNonQuery();
        conecction.Close();
        return filas;
    }

    public int Delete(int id)
    {
        string query = "DELETE FROM productos WHERE idProducto = @id";
        using var conecction = new SqliteConnection(cadenaConexion);
        conecction.Open();

        var command = new SqliteCommand(query, conecction);
        command.Parameters.Add(new SqliteParameter("@id", id));
       
        int filas = command.ExecuteNonQuery();
        conecction.Close();
        return filas;
    }



}
/*
  using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var tarea = new Tarea
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Id_tablero = Convert.ToInt32(reader["id_tablero"]),
                        Nombre = reader["nombre"].ToString(),
                        EstadoTarea = (Estado)Enum.Parse(typeof(Estado), reader["estado"].ToString()),
                        Descripcion = reader["descripcion"].ToString(),
                        Color = reader["color"].ToString(),
                        Id_usuario_asignado = reader["id_usuario_asignado"] != DBNull.Value ? Convert.ToInt32(reader["id_usuario_asignado"]) : (int?)null
                    };
                    tareas.Add(tarea);
                }
            }
*/