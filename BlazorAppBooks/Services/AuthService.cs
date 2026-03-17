using BlazorAppLibreria.Models;
using Microsoft.AspNetCore.Identity.Data;
using MySql.Data.MySqlClient;
namespace BlazorAppLibreria.Services
{
    public class AuthService
    {
        private string connectionString = "server=localhost;port=3306;database=biblioteca;user=root;password=;";
       
        private bool Login(Utente userToAdd) 
        {
            bool DoesUserExist = false;
            using (var conn = new MySqlConnection(connectionString)) 
            {
                conn.Open();
                var query = "SELECT * FROM tblutenti WHERE email = @email AND passowrd = @password";
                using (var cmd = new MySqlCommand(query, conn)) 
                {
                    cmd.Parameters.AddWithValue("@email", userToAdd.email);
                    cmd.Parameters.AddWithValue("@password", userToAdd.password);
                    cmd.ExecuteNonQuery();

                    if (query == null)
                    {
                        DoesUserExist = false;
                    }
                    else
                    {
                        DoesUserExist = true;

                    }

                }
            }

            return DoesUserExist;




        }

        private void Registrazione(Utente userToAdd) 
        {
         
            
        
        
        
        }

    }
}
