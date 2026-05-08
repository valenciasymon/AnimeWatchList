using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Net.Mail;

namespace AnimeWatchList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StartProgram();

            Console.ReadKey();
        }

        static void StartProgram()
        {
            while (true)
            {
                int input = MainMenu();

                switch (input)
                {
                    case 1:
                        Register();
                        break;
                    case 2:
                        Login();
                        break;
                    case 3:
                        Console.WriteLine("exiting ..");
                        Console.ReadKey();
                        return;
                   
                }
            }
            
        }

        static int MainMenu()
        {
            Console.Clear();
            string[] mainMenu =
            {
                "=== Anime Watch List ===",
                "1. Register",
                "2. Login",
                "3. Exit"
            };

            foreach (string item in mainMenu)
            {
                Console.WriteLine(item);
            }
            int input = ValidInt("Enter 1 - 3: ", 1, 3);

            return input;

        }

        static void Register()
        {
            string name = ValidString("Enter a Username:");
            Console.WriteLine();

            string email = ValidEmail("Enter a Email: ");
            Console.WriteLine();

            string pword = BCrypt.Net.BCrypt.HashPassword(ValidString("Enter Password: "));

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO users(username,email,password) " +
                        "VALUES(@name,@email,@pword);";

                    SqlCommand cmd = new SqlCommand(query,conn);

                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pword", pword);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine();
                    Console.WriteLine("User Has Been Registered");
                    Console.ReadKey();
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Failed to Register");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static void Login()
        {
            string mail = ValidEmail("Enter Your Email: ");
            Console.WriteLine();
            string pword = ValidString("Enter Your Password: ");

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id,password FROM users WHERE email = @mail;";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@mail",mail);

                    int userId = 0;
                    string storedHashed = "";

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userId = Convert.ToInt32(reader["id"]);
                            storedHashed = Convert.ToString(reader["password"]);
                        }
                        else
                        {
                            Console.WriteLine("User Not Found");
                            Console.ReadKey();
                            return;
                        }
                    }

                    bool isCorrect = BCrypt.Net.BCrypt.Verify(pword, storedHashed);

                    if (isCorrect)
                    {
                        Console.Clear();
                        Console.WriteLine("Login Successful");
                        Console.ReadKey();
                        
                        UserMenu(userId);
                    }
                    else
                    {
                        Console.WriteLine("Wrong Password");

                        Console.ReadKey();
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Login Failed");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static void DisplayUserMenu()
        {
            string[] userMenu =
            {
                "=== Anime Watch List ===",
                "1. View My Anime List",
                "2. Add Anime",
                "3. Search Anime",
                "4. Favorite Anime",
                "5. Delete Anime",
                "6. Logout",
            };

            foreach (string item in userMenu)
            {
                Console.WriteLine(item);
            }
        }

        static void UserMenu(int userId)
        {
            while (true)
            {
                Console.Clear();
                DisplayUserMenu();

                int input = ValidInt("Enter 1 - 6", 1, 6);

                switch (input)
                {
                    case 1:
                        ViewAll(userId);
                        break;
                    case 2:
                        AddAnime(userId);
                        break;
                    case 3:
                        Search(userId);
                        break;
                    case 4:
                        Favorite(userId);
                        break;
                    case 5:
                        Delete(userId);
                        break;
                    case 6:
                        Console.WriteLine("Logging out");
                        Console.ReadKey();
                        return;
                }
            }
        }

        static void ViewAll(int userId)
        {
            Console.WriteLine();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM animes WHERE user_id = @id;";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id",userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool hasRows = false;

                        while (reader.Read())
                        {
                            hasRows = true;

                            bool isfavorite = Convert.ToBoolean(reader["isfavorite"]);

                            string favorite = isfavorite ? "Favorite" : "Not Favorite";

                            Console.WriteLine($"Title: {reader["title"]} | "
                                + $"Genre: {reader["genre"]} | " +
                                $"Episodes: {reader["episodes"]} | " +
                                $"Rating: {reader["rating"]} | " +
                                $"Favorite: {favorite}");
                            Console.WriteLine();
                        }


                        if (!hasRows)
                        {
                            Console.WriteLine("No anime found");
                            Console.ReadKey();
                            return;
                        }
                    }

                    
                }

                Console.ReadKey();
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed to load anime list");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static void AddAnime(int userId)
        {
            Console.WriteLine();
            string name = ValidString("Enter Anime Name: ");

            Console.WriteLine();
            string genre = ValidString("Enter Anime Genres: ");

            Console.WriteLine();
            int episodes = ValidInt("Anime Episodes: ",1,3200);

            Console.WriteLine();
            double rating = ValidDouble("Give Anime Rating: ",1,10);

            Console.WriteLine();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO animes(user_id,title,genre,episodes,rating)" +
                        " VALUES(@userId,@name,@genre,@episodes,@rating);";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@userId",userId);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@genre",genre);
                    cmd.Parameters.AddWithValue("@episodes", episodes);
                    cmd.Parameters.AddWithValue("@rating", rating);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Anime Added");
                    Console.ReadKey();
                }
            }
            catch(SqlException e) when (e.Number == 2627 || e.Number == 2601)
            {
                Console.WriteLine("Anime Already Exist");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
            catch(Exception e)
            {
                Console.WriteLine("Failed To Add Anime");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static void Search(int userId)
        {
            Console.WriteLine();
            string title = ValidString("Search Anime Name: ");
            Console.WriteLine();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM animes WHERE title = @title AND user_id = @userId;";

                    SqlCommand cmd = new SqlCommand(query,conn);

                    cmd.Parameters.AddWithValue("@title",title);
                    cmd.Parameters.AddWithValue("@userId",userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("Anime Not Found");
                            Console.ReadKey();
                            return;
                        }
                        while (reader.Read())
                        {
                            bool isfavorite = Convert.ToBoolean(reader["isfavorite"]);
                            string favorite = isfavorite ? "Favorite" : "Not Favorite";


                            Console.WriteLine($"Name: {reader["title"]} | "+
                                $"Genre: {reader["genre"]} | "+ $"Episodes: {reader["episodes"]} | " 
                                + $"Rating: { reader["rating"]} | " + $"Favorite: { favorite}" );
                            Console.WriteLine();
                        }
                    }
                }
                
                Console.ReadKey();
            }
            catch(Exception e)
            {
                Console.WriteLine("Failed To Search");
                Console.WriteLine();
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static void Favorite(int userId)
        {
            ViewAll(userId);
            Console.WriteLine();
            string title = ValidString("Enter Anime Name: ");
            Console.WriteLine();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = "UPDATE animes SET isfavorite = @favorite WHERE title = @title AND user_id = @userId;";
                    SqlCommand cmd = new SqlCommand(query,conn);

                    cmd.Parameters.AddWithValue("@favorite",1);
                    cmd.Parameters.AddWithValue("@userId",userId);
                    cmd.Parameters.AddWithValue("@title",title);

                    if (cmd.ExecuteNonQuery() < 1)
                    {
                        Console.WriteLine("No Anime Found");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("Anime is Now Favorited!");
                        Console.ReadKey();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed To Favorite");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static void Delete(int userId)
        {
            ViewAll(userId);
            Console.WriteLine();
            string title = ValidString("Enter Anime Name:");
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM animes WHERE user_id = @id AND title = @title;";

                    SqlCommand cmd = new SqlCommand(query,conn);

                    cmd.Parameters.AddWithValue("@id",userId);
                    cmd.Parameters.AddWithValue("@title",title);

                    if (cmd.ExecuteNonQuery() < 1)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Anime Not Found");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Deleted Successfully");
                        Console.ReadKey();
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine();
                Console.WriteLine("Failed to Delete");
                Debug.WriteLine(e.Message);
                Console.ReadKey();
            }
        }

        static int ValidInt(string message,int min,int max)
        {
            int num = 0;
            while (true)
            {
                Console.WriteLine(message);
                string input = Console.ReadLine();

                if (int.TryParse(input, out num))
                {
                    if(num< min || num > max)
                    {
                        Console.WriteLine($"Enter numbers between {min} and {max}");

                        continue;
                    }
                    else
                    {
                        return num;
                    }
                }
                Console.WriteLine($"Enter numbers between {min} and {max}");
            }
        }

        static double ValidDouble(string message,int min,int max)
        {
            double num = 0;
            while (true)
            {
                Console.WriteLine(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out num))
                {
                    if (num < min || num > max)
                    {
                        Console.WriteLine($"Enter numbers between {min} and {max}");

                        continue;
                    }
                    else
                    {
                        return num;
                    }
                }
                Console.WriteLine($"Enter numbers between {min} and {max}");
            }
        }

        static string ValidString(string message)
        {
            string input;

            do
            {
                Console.WriteLine(message);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }

        static string ValidEmail(string message)
        {

            while (true)
            {
                string input = ValidString(message);

                try
                {
                    MailAddress mail = new MailAddress(input);
                    return mail.Address;
                }
                catch(Exception e)
                {
                    Console.WriteLine("Invalid Email");
                    Debug.WriteLine(e.Message);
                }
            }
        }

        static SqlConnection GetConnection()
        {
            string connString = "Server=localhost\\SQLEXPRESS;" +
                "Database=AnimeWatchList;" +
                "Trusted_Connection=true;" +
                "TrustServerCertificate=True;";
            return new SqlConnection(connString);
        }


        
    }
}
