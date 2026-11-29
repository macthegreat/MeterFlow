using MeterFlow.Models;

namespace MeterFlow.DTOs;

public class CreatOrganizationDto
{
    
    public string Name {get; set;}
    public string Slug {get;set;}
    public string BillingEmail {get;set;}
    public string Status {get; set;}

}