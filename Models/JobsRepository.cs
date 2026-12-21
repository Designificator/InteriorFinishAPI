using Npgsql;
using System.Data;

namespace InteriorFinishAPI.Models
{
    public class JobsRepository(NpgsqlConnection connection) : IJobsRepository, IDisposable
    {
        public async Task<IEnumerable<Process>> GetAll()
        {
            var Processs = new List<Process>();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT code, name, category, asociated_mat FROM public.building_jobs;";
            await connection.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (reader is not null)
            {
                while (await reader.ReadAsync())
                {
                    Processs.Add(new Process(
                                code: Convert.ToString(reader["code"]),
                                name: Convert.ToString(reader["name"]),
                                category: Convert.ToString(reader["category"]),
                                material: Convert.ToString(reader["asociated_mat"])
                            ));
                }
            }
            await connection.CloseAsync();
            return Processs.ToList();
        }
        public async Task<IEnumerable<Process>> GetByMaterial(string category, string material)
        {
            var Processs = new List<Process>();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"SELECT code, name, category, asociated_mat FROM public.building_jobs WHERE lower(category) = '{category.ToLower()}' and lower(name) LIKE '%{material.ToLower()}%';";
            await connection.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (reader is not null)
            {
                while (await reader.ReadAsync())
                {
                    Processs.Add(new Process(
                                code: Convert.ToString(reader["code"]),
                                name: Convert.ToString(reader["name"]),
                                category: Convert.ToString(reader["category"]),
                                material: Convert.ToString(reader["asociated_mat"])
                            ));
                }
            }
            await connection.CloseAsync();
            return Processs.ToList();
        }
        public async Task<string> TestDB()
        {
            string result = string.Empty;
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT grantee, privilege_type, table_schema, table_name FROM information_schema.role_table_grants WHERE grantee = current_user;";
            await connection.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (reader is not null)
            {
                while (await reader.ReadAsync())
                {
                    result += reader["privilege_type"].ToString() + ' ' + reader["table_schema"].ToString() + ' ' + reader["table_name"].ToString();
                    result += '\n';
                }
            }
            return result;
        }
       
        private static void AddParameters(NpgsqlCommand command, Process Process)
        {
            var parameters = command.Parameters;

            parameters.AddWithValue("@code", Process._code);
            parameters.AddWithValue("@name", Process._name ?? string.Empty);
            parameters.AddWithValue("@category", Process._category ?? string.Empty);
            parameters.AddWithValue("@asociated_mat", Process._material ?? string.Empty);
        }


        public void Dispose()
        {
            if (connection.State != ConnectionState.Closed)
            {
                connection.Close();
            }
            GC.SuppressFinalize(this);
        }
    }
}
