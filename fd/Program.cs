using System.Data.Common;
using Npgsql;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
namespace fd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Host=localhost;Port=1433;Database=db;Username=sa;Password=ChangeThisPassword!;";
            
            DbProviderFactory factory = NpgsqlFactory.Instance;

            using (DbConnection connection = factory.CreateConnection())
            {
                connection.ConnectionString = connectionString;
                connection.Open();
                Console.WriteLine("Подключение к базе установлено.\n");


                using (DbCommand command = connection.CreateCommand())
                {
                    //NewUser("fyz", 12, connection);
                    SelectUser(connection,1);
                    //DelitedUser(connection, 1);
                    SelectTask(connection,1);
                }
            }

        }
        static void NewUser(string username,int age, DbConnection connection)
        {
            using (DbCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                        INSERT INTO Users (name, age) 
                        VALUES (@name, @age)
                        RETURNING Id;";

                DbParameter p1 = cmd.CreateParameter();
                p1.ParameterName = "@name";
                p1.Value = username;
                cmd.Parameters.Add(p1);

                DbParameter p2 = cmd.CreateParameter();
                p2.ParameterName = "@age";
                p2.Value = age;
                cmd.Parameters.Add(p2);

                cmd.ExecuteNonQuery();
            }
        }
        static void SelectUser(DbConnection connection, int Uid)
        {
            using (DbCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                        SELECT id, name, age 
                        FROM users 
                        WHERE id = @id;";

                DbParameter p = cmd.CreateParameter();
                p.ParameterName = "@id";
                p.Value = Uid;
                cmd.Parameters.Add(p);

                using (DbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string name = reader.GetString("name");
                        int age = reader.GetInt32("age");

                        Console.WriteLine($"Пользователь: Id = {id}, Имя = {name}, Возраст = {age}");
                    }
                }
            }
        }
        static void DelitedUser(DbConnection connection, int Uid)
        {
            using (DbCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                        DELETE FROM users 
                        WHERE id = @id;";

                DbParameter p = cmd.CreateParameter();
                p.ParameterName = "@id";
                p.Value = Uid;
                cmd.Parameters.Add(p);
                cmd.ExecuteNonQuery();
            }
        }
        static void SelectTask(DbConnection connection,int taskId)
        {
            using (DbCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT u.name
                    FROM task t
                    JOIN users u ON t.idusers = u.id
                    WHERE t.id = @taskId;";

                DbParameter p = cmd.CreateParameter();
                p.ParameterName = "@taskId";
                p.Value = taskId;
                cmd.Parameters.Add(p);

                

                Console.WriteLine($"пользователь задачи {cmd.ExecuteScalar()}");
                
                
            }
        }
    }
}
/*command.CommandText = sql;
                    DbParameter idParameter = command.CreateParameter();
                    idParameter.ParameterName = "@id";
                    idParameter.Value = 1;
                    command.Parameters.Add(idParameter);

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Name - {reader.GetString(0)}, description - {reader.GetString(1)}");
                        }
                    }*/