namespace MeterFlow.Models;

public class User
{
    public int Id {get; set;}
    public string Email {get;set;}=string.Empty;
    public string PasswordHash {get;set;}=string.Empty;
    public string DisplayName {get;set;}=string.Empty;
    public string Status {get;set;}
    public DateTime CreatedAt {get; set;}=DateTime.UtcNow;
    public DateTime UpdatedAt {get;set;} =DateTime.UtcNow;

}