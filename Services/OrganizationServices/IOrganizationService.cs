using MeterFlow.Models;

namespace MeterFlow.Services.OrganizationService;

public interface IOrganizationService
{
    List<Organization> GetAllOrganization();

    Organization? GetOrganizationById(int id);

    Organization CreateNewOrganization();
}