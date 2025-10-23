using Duende.IdentityServer.Models;
using Duende.IdentityServer.Stores;

namespace IdentityServer;

public class MyClientStore: IClientStore
{
    public Task<Client?> FindClientByIdAsync(string clientId)
    {
        throw new NotImplementedException();
    }
}