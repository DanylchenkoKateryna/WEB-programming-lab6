namespace ProjectService.HttpClients;

public interface IEmployeeServiceClient
{
    Task<EmployeeInfo?> GetEmployeeAsync(int id);
    Task<bool> EmployeeExistsAsync(int id);
}
