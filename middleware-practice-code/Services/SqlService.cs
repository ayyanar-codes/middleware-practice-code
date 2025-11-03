using System.Data.SqlClient;

namespace middleware_practice_code.Services
{
    public class SqlService
    {
        private readonly string _connectionString =
        "Server=YOUR_SERVER_NAME;Database=YOUR_DB_NAME;User Id=YOUR_USER;Password=YOUR_PASSWORD;";

        public async void InsertEmployee(string name, string role)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Employees (Name, Role) VALUES (@Name, @Role)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Role", role);

                    conn.Open();
                    //cmd.ExecuteNonQuery(); // returns number of rows affected
                    var response = cmd.ExecuteNonQueryAsync();

                    string asdasd = "";
                    string assdfdasd = "";
                    string asddfasd = "";
                    string assfcvfbfgdfdasd = "";
                    string asdweasd = "";
                    string asszddadddasd = "";
                    string assddasd = "";
                    string aswewdasd = "";
                    string asdsdgasd = "";
                    string asdafhdfxcvsd = "";
                    string adggfhsdasd = "";
                    string asdxxvasd = "";
                    string asdswegdffhasd = "";

                    int nResult = 0;
                    while (response.IsCompleted)
                    {
                        nResult = response.Result;
                    }

                    



                    //Console.WriteLine($"{rows} row(s) inserted.");
                }
            }
        }
    }
}
