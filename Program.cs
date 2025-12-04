using School.Class;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace School
{
    class Program
    {
        private const string ConnectionString = "YOUR_CONNECTION_STRING_HERE";

        private const string TuitionApiUrl =
            "https://mocki.io/v1/e6efa257-2088-4dcb-b076-d1245aaf697c";

        static async Task Main(string[] args)
        {
            Console.Write("What is the student's name? ");
            string name = Console.ReadLine();

            Console.Write("What is the student's registration number? ");
            int registration = int.Parse(Console.ReadLine());

            Console.Write("What is the student's birthday (dd/MM/yyyy)? ");
            DateTime birthTime = DateTime.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine("Select the education level:");
            Console.WriteLine("1 - LowSchool");
            Console.WriteLine("2 - Fundamental");
            Console.WriteLine("3 - HighSchool");

            Console.Write("Choose: ");
            int input = int.Parse(Console.ReadLine());

            LevelEducation educationLevel = SelectEducationLevel(input);

            Students student = new Students(name, registration, birthTime, educationLevel);

            decimal? monthlyPrice = await GetMonthlyPrice(student.EducationLevel);

            if (monthlyPrice == null)
                return;

            await SaveStudentAsync(student, monthlyPrice.Value);

            Console.WriteLine();
            Console.WriteLine(student);
            Console.WriteLine($"Monthly Tuition: R$ {monthlyPrice:0.00}");
            Console.WriteLine("Student saved in database successfully!");
        }

        static LevelEducation SelectEducationLevel(int option)
        {
            return option switch
            {
                1 => LevelEducation.LowSchool,
                2 => LevelEducation.Fundamental,
                3 => LevelEducation.HighSchool,
                _ => LevelEducation.LowSchool
            };
        }

        static async Task<decimal?> GetMonthlyPrice(LevelEducation level)
        {
            using var http = new HttpClient();

            var response = await http.GetFromJsonAsync<MonthlyPricesResponse>(TuitionApiUrl);

            if (response == null || response.MonthlyPrices == null)
                return null;

            string key = level.ToString();

            if (response.MonthlyPrices.TryGetValue(key, out decimal price))
                return price;

            return null;
        }

        static async Task SaveStudentAsync(Students student, decimal monthlyPrice)
        {
            using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();

            const string sql = @"
                INSERT INTO Students
                    (Name, Registration, BirthTime, Age, EducationLevel, MonthlyPrice)
                VALUES
                    (@Name, @Registration, @BirthTime, @Age, @EducationLevel, @MonthlyPrice);";

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Registration", student.Registration);
            command.Parameters.AddWithValue("@BirthTime", student.BirthTime.Date);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@EducationLevel", (int)student.EducationLevel);
            command.Parameters.AddWithValue("@MonthlyPrice", monthlyPrice);

            await command.ExecuteNonQueryAsync();
        }
    }
}
