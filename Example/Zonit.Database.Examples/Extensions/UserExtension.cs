using Zonit.Database.Examples.Entities;

namespace Zonit.Database.Examples.Extensions;

public class UserExtension : IDatabaseExtension<UserModel>
{
    public async Task<UserModel?> InitializeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var model = new UserModel
        {
            Id = id,
            Name = "UserName",
        };

        return await Task.FromResult(model);
    }
}

