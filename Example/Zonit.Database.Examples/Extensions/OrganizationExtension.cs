using Zonit.Database.Examples.Entities;

namespace Zonit.Database.Examples.Extensions;

public class OrganizationExtension : IDatabaseExtension<OrganizationModel>
{
    public async Task<OrganizationModel?> InitializeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var model = new OrganizationModel
        {
        };

        return await Task.FromResult(model);
    }
}

