
namespace MeterFlow.Models;

public class Organization
{
    public int Id {get;set;}
    public string Name {get; set;}
    public string Slug {get;set;}
    public string Status {get;set;}
    public string DefaultCurrency {get; set;}
    public string BillingEmail {get;set;}
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
    public DateTime UpdatedAt {get;set;}= DateTime.UtcNow;

}

