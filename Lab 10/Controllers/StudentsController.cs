using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentsController(IConfiguration configuration) : ControllerBase
{
    private SqlConnection GetConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("DefaultConnection is not configured.");

        return new SqlConnection(connectionString);
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetStudents()
    {
        var students = new List<Student>();
        using var connection = GetConnection();
        using var command = new SqlCommand("SELECT Id, Name, Email, Course FROM Students ORDER BY Id", connection);
        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
            students.Add(ReadStudent(reader));

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetStudent(int id)
    {
        using var connection = GetConnection();
        using var command = new SqlCommand(
            "SELECT Id, Name, Email, Course FROM Students WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        using var reader = command.ExecuteReader();

        if (reader.Read())
            return Ok(ReadStudent(reader));

        return NotFound();
    }

    [HttpPost]
    public ActionResult<Student> AddStudent([FromBody] Student student)
    {
        using var connection = GetConnection();
        using var command = new SqlCommand("""
            INSERT INTO Students (Name, Email, Course)
            VALUES (@Name, @Email, @Course);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """, connection);
        AddStudentParameters(command, student);
        connection.Open();
        student.Id = Convert.ToInt32(command.ExecuteScalar());
        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateStudent(int id, [FromBody] Student student)
    {
        using var connection = GetConnection();
        using var command = new SqlCommand("""
            UPDATE Students
            SET Name = @Name, Email = @Email, Course = @Course
            WHERE Id = @Id
            """, connection);
        command.Parameters.AddWithValue("@Id", id);
        AddStudentParameters(command, student);
        connection.Open();
        var rows = command.ExecuteNonQuery();
        return rows == 0 ? NotFound() : Ok("Student updated successfully.");
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteStudent(int id)
    {
        using var connection = GetConnection();
        using var command = new SqlCommand("DELETE FROM Students WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        var rows = command.ExecuteNonQuery();
        return rows == 0 ? NotFound() : Ok("Student deleted successfully.");
    }

    private static Student ReadStudent(SqlDataReader reader)
    {
        return new Student
        {
            Id = Convert.ToInt32(reader["Id"]),
            Name = reader["Name"].ToString()!,
            Email = reader["Email"].ToString()!,
            Course = reader["Course"].ToString()!
        };
    }

    private static void AddStudentParameters(SqlCommand command, Student student)
    {
        command.Parameters.AddWithValue("@Name", student.Name);
        command.Parameters.AddWithValue("@Email", student.Email);
        command.Parameters.AddWithValue("@Course", student.Course);
    }
}
