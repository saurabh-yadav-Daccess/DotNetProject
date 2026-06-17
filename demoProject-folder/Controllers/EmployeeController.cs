using demoProject_folder.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace demoProject_folder.Controllers
{
    [ApiController]
    [Route("api/")]
    public class EmployeeController : Controller
    {
        private readonly IConfiguration _configuration;

        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet("employees")]
        public IActionResult GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            string? conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT Id, Name, Email, Salary FROM Employees";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"])
                    });
                }
            }

            return Ok(employees);
        }

        [HttpPost("InsertCity")]
        public IActionResult InsertCity(City city)
        {

            string? conStr = _configuration.GetConnectionString("DefaultConnection");

            using(SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM City WHERE CityName = @CityName";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@CityName", city.CityName);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    return BadRequest("City already exists");
                }

                string query   = "INSERT INTO City (CityName) values (@CityName)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CityName", city.CityName);
                

                int result = cmd.ExecuteNonQuery();

                if (result >0)
                {
                    return Ok("City Insert Successfully");
                }

                return BadRequest("Failed to insert City");


            }
        }

        [HttpGet("cities")]

        public IActionResult GetallCity()
        {
            List<City> cities = new List<City>();
            string? conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr)) 
            {
                string query = "SELECT * FROM City";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cities.Add(new City
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        CityName = reader["CityName"].ToString()
                    });
                }
            }
                return Ok(cities);
        }


        [HttpPost("EmpDetails")]
        public IActionResult InsertEmpDtails(EmpDetails empDetails)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string? conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // Check City Exists
                string cityCheckQuery = "SELECT COUNT(*) FROM City WHERE Id = @CityId";

                SqlCommand cityCmd = new SqlCommand(cityCheckQuery, con);
                cityCmd.Parameters.AddWithValue("@CityId", empDetails.CityId);

                int cityExists = (int)cityCmd.ExecuteScalar();

                if (cityExists == 0)
                {
                    return BadRequest("Invalid CityId. City does not exist.");
                }

                string query = @"INSERT INTO EmpDetails
                        (Name, Emails, Mobile, CityId)
                        VALUES
                        (@Name, @Emails, @Mobile, @CityId)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", empDetails.Name);
                cmd.Parameters.AddWithValue("@Emails", empDetails.Emails);
                cmd.Parameters.AddWithValue("@Mobile", empDetails.Mobile);
                cmd.Parameters.AddWithValue("@CityId", empDetails.CityId);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Employee Details Inserted Successfully");
                }

                return BadRequest("Insert Failed");
            }
        }

        [HttpGet("GetEmpDetails")]

        public IActionResult GetEmpDetails()
        {
            List<EmpDetails> empDetails = new List<EmpDetails>();
            string? conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM EmpDetails";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                
                    empDetails.Add(new EmpDetails
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["name"].ToString() ?? "",
                        Emails = reader["emails"].ToString() ?? "",
                        Mobile = reader["mobile"].ToString() ?? "",
                        CityId = Convert.ToInt32(reader["CityId"])
                    });
                }
            return Ok(empDetails);


        }

        [HttpPut("EmpDetails/{id}")]
        public IActionResult UpdateEmpDetails(int id, EmpDetails empDetails)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            string? conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string query = @"UPDATE EmpDetails
                         SET Name = @Name,
                             Emails = @Emails,
                             Mobile = @Mobile,
                             CityId = @CityId
                         WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", empDetails.Name);
                cmd.Parameters.AddWithValue("@Emails", empDetails.Emails);
                cmd.Parameters.AddWithValue("@Mobile", empDetails.Mobile);
                cmd.Parameters.AddWithValue("@CityId", empDetails.CityId);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Employee Updated Successfully");
                }

                return NotFound("Employee Not Found");
            }
        }


    }

    

}
