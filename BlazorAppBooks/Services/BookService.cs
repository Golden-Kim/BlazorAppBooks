using BlazorAppBooks.Models;
using MySql.Data.MySqlClient;
namespace BlazorAppBooks.Services
{
    public class BookService
    {
        private string connectionString = "server=localhost;port=3306;database=biblioteca;user=root;password=;";


        public List<Libro> GetBooks()
        {
            var lista = new List<Libro>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var query = "SELECT * FROM tbllibri";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Libro
                            {
                                id = reader.GetInt32("idLibro"),
                                titolo = reader.GetString("titolo"),
                                autore = reader.GetString("autore"),
                                anno = reader.GetInt32("anno"),
                                categoria = reader.GetString("categorie")
                            });

                        }

                    }
                }
                return lista;
            }

        }

        public void AddBook(Libro libro) 
        {
            using (var conn = new MySqlConnection(connectionString)) 
            {
                conn.Open();
                var query = "INSERT INTO tbllibri (idLibro, titolo, autore, categorie, anno) VALUES (@idLibro, @titolo, @autore, @categorie, @anno)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idLibro", libro.id);
                    cmd.Parameters.AddWithValue("@titolo", libro.titolo);
                    cmd.Parameters.AddWithValue("@autore", libro.autore);
                    cmd.Parameters.AddWithValue("@categorie", libro.categoria);
                    cmd.Parameters.AddWithValue("@anno", libro.anno);
                    cmd.ExecuteNonQuery();
                }

            }
        }
        public void UpdateBook(Libro libro) 
        {

            using(var conn = new MySqlConnection(connectionString)) 
            {
                conn.Open();
                var query = "UPDATE tbllibri SET titolo = @titolo, autore = @autore, categorie = @categorie, anno = @anno WHERE idLibro = @idLibro";
                using (var cmd = new MySqlCommand(query, conn)) 
                {
                    cmd.Parameters.AddWithValue("@idLibro", libro.id);
                    cmd.Parameters.AddWithValue("@titolo", libro.titolo);
                    cmd.Parameters.AddWithValue("@autore", libro.autore);
                    cmd.Parameters.AddWithValue("@categorie", libro.categoria);
                    cmd.Parameters.AddWithValue("@anno", libro.anno);
                    cmd.ExecuteNonQuery();
                }
            }

        
        }
        public void DeleteBook(int id)
        {
            using (var conn = new MySqlConnection(connectionString)) 
            {
                var query = "DELETE FROM tbllibri WHERE idLibro = @idLibro";
                using (var cmd = new MySqlCommand(query, conn)) 
                {
                    cmd.Parameters.AddWithValue("@idLibro", id);
                    cmd.ExecuteNonQuery();

                }
            }
            
        
        }

    }
}
