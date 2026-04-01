using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;//import the namespace to communicate with the sql server database.
using System.Data;
using WIthoutServices_RepositorieClassesImplemetationIndotnetcore.Models;
namespace WIthoutServices_RepositorieClassesImplemetationIndotnetcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]//beacuse of  these attrbutes our normal class is converted to Dotnetcore api controller class.
    //in this Dotnetcore api controller class we can write our api methods like get,post,put,delete etc.
    public class EmployeeController : ControllerBase
    {
        string connectionString = "data source=DESKTOP-13B42NJ;integrated security=yes;Encrypt=True;TrustServerCertificate=True;initial catalog=hotelmanagement";
        [HttpGet]
        [Route("GetAllEmployee")]
        //we can write shortcut this way also [HttpGet("GetAllEmployee")] instead of writing [HttpGet] and [Route("GetAllEmployee")] separately.
        public async Task<IActionResult> GetAllEmployee()//it will fetch/read total data from database table
        {
            try
            {
                List<Employee> lstemp = new List<Employee>();
                {
                    // using (SqlConnection con = new SqlConnection(connectionString))//we can also set connection string in constructor of sqlconnection class
                    //(or) we can set connection string like this
                    using (SqlConnection con = new SqlConnection())
                    {
                        con.ConnectionString = connectionString;//we can also set connection string like this
                        con.Open();//open method will open the connection to the database
                        SqlCommand cmd = new SqlCommand("Usp_GetEmployee", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataReader reader = await cmd.ExecuteReaderAsync();//will return results of select statement
                        while (reader.Read())//while loop will run until there are records to read from the database
                        {
                            Employee emp = new Employee();
                            emp.empid = Convert.ToInt32(reader["empid"]);
                            emp.empname = Convert.ToString(reader["empname"]);
                            emp.empsalary = Convert.ToInt32(reader["empsalary"]);
                            lstemp.Add(emp);//adding the employee object to the list of employee
                        }
                        con.Close();//close method will close the connection to the database
                    } 
                }
                return StatusCode(StatusCodes.Status200OK, lstemp);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "server not found");
            }
        }

        [HttpGet]
        [Route("GetEmployeeById/{empid}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] int empid)//it will take data based on inputparameter.
        {//Task represents aynchronous opertion that can return a value.
         //In this case, the method returns a Task<IActionResult>,
         //which means it will eventually produce an IActionResult when the asynchronous operation is complete.
         //The async keyword indicates that the method contains asynchronous code and can use the await keyword to wait for asynchronous operations to complete without blocking the thread.
            try
            {
                Employee emp = new Employee();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
//using statement is used to delete the object after use. it will automatically call the dispose method of the object to release the resources.
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Usp_GetEmployeeId", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empid", empid);//here passing the data to stordprocedure parameters.
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        emp.empid = Convert.ToInt32(dr["empid"]);//adding the value of empid from the database to the emp object  empid property.
                        emp.empname = Convert.ToString(dr["empname"]);//adding the value of empname from the database to the emp object  empname property.
                        emp.empsalary = Convert.ToInt32(dr["empsalary"]);//adding the value of empsalary from the database to the emp object  empsalary property.
                    }
                    con.Close();
                }
                return StatusCode(StatusCodes.Status200OK, emp);
            }
            catch (Exception ex)
            {//if any error occured in api project we return the status code:500 internal server error with user friendly message to the client.
                return StatusCode(StatusCodes.Status500InternalServerError, "server not found");//send userfriendly message to our api .
               // return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);//don't send orginal error message to api
            }
        }



        [HttpPost]//insert purpose use this Addemployee
        [Route("AddEmployee")]//routename describe here.
        public async Task<IActionResult> Post([FromBody] Employee empdetail)
        {
            try
            {
                //!ModelState.IsValid is used to check whether the model state is valid or not. If the model state is not valid, it will return a status code with a message to the client. If the model state is valid, it will proceed to add the employee data to the database.
                if (!ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState);
                }
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Usp_AddEmployee_New", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empname", empdetail.empname);
                    cmd.Parameters.AddWithValue("@empsalary", empdetail.empsalary);
                    con.Open();//we must open the connection manualay
                    await cmd.ExecuteNonQueryAsync();
                    con.Close();//we must close the connection.
                }
                return StatusCode(StatusCodes.Status201Created, "employee added sucessfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "server not found");
            }
        }

        [HttpPut]//update the data purpose we are used.
        [Route("UpdateEmployee")]
        public async Task<IActionResult> Put([FromBody] Employee empdetail)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    return StatusCode(StatusCodes.Status400BadRequest, ModelState);
                }
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("Usp_UpdateEmployee", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empid", empdetail.empid);
                    cmd.Parameters.AddWithValue("@empsalary", empdetail.empsalary);
                    cmd.Parameters.AddWithValue("@empname", empdetail.empname);
                    con.Open();
                    await cmd.ExecuteNonQueryAsync();
                    con.Close();
                }
                return StatusCode(StatusCodes.Status200OK, "employee updated sucessfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "server not found");
            }
        }

        [HttpDelete]
        [Route("DeleteEmployeeByEmpid")]
        //by default if you are not apply [FromRoute] or [FromQuery] attribute to Api method,
        //by default it will consider as  [FromQuery] attribute.(so we need to pass data inthe form of ? (QueryString)
        public async Task<IActionResult> delete(int empid)
        {//angular or react or mobile team will send the data to our api.
         //that is called input Payload .(or)Request body(or)input paramtertes
            if (empid < 0)
            {//StatusCode() is a method.this method having 2 paramters.1st one is statuscode need to pass 2.pass the userfriendly message.
                return StatusCode(StatusCodes.Status400BadRequest, "bad request");
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {

                    SqlCommand cmd = new SqlCommand("Usp_DeleteEmployee", con);//Usp_DeleteEmployee
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empid", empid);
                    con.Open();
                    await cmd.ExecuteNonQueryAsync();
                    con.Close();
                }
                return StatusCode(StatusCodes.Status200OK, "content deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "server not found");
            }
        }
    }
}
