using Lab_11.Models;
using Microsoft.Data.SqlClient;

namespace Lab_11.DAL;

public class ServiceRequestRepository
{
    private readonly string _connectionString;

    public ServiceRequestRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("CampusConnection")
            ?? throw new InvalidOperationException("CampusConnection is not configured.");
    }

    public List<ServiceRequest> GetAll()
    {
        var requests = new List<ServiceRequest>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT RequestId, StudentName, Department, ServiceType, Description, Priority, Status, RequestDate FROM ServiceRequests ORDER BY RequestId DESC",
            connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            requests.Add(new ServiceRequest
            {
                RequestId = Convert.ToInt32(reader["RequestId"]),
                StudentName = reader["StudentName"].ToString() ?? "",
                Department = reader["Department"].ToString() ?? "",
                ServiceType = reader["ServiceType"].ToString() ?? "",
                Description = reader["Description"].ToString() ?? "",
                Priority = reader["Priority"].ToString() ?? "",
                Status = reader["Status"].ToString() ?? "",
                RequestDate = Convert.ToDateTime(reader["RequestDate"])
            });
        }
        return requests;
    }

    public void Insert(ServiceRequest request)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"INSERT INTO ServiceRequests
              (StudentName, Department, ServiceType, Description, Priority, Status)
              VALUES (@StudentName, @Department, @ServiceType, @Description, @Priority, 'Pending')",
            connection);
        command.Parameters.AddWithValue("@StudentName", request.StudentName);
        command.Parameters.AddWithValue("@Department", request.Department);
        command.Parameters.AddWithValue("@ServiceType", request.ServiceType);
        command.Parameters.AddWithValue("@Description", request.Description);
        command.Parameters.AddWithValue("@Priority", request.Priority);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateStatus(int id, string status)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "UPDATE ServiceRequests SET Status = @Status WHERE RequestId = @RequestId",
            connection);
        command.Parameters.AddWithValue("@Status", status);
        command.Parameters.AddWithValue("@RequestId", id);
        connection.Open();
        command.ExecuteNonQuery();
    }
}
