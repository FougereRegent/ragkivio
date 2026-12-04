using Microsoft.EntityFrameworkCore;
using Ragkivio.Application.User.Services;

namespace Ragkivio.Persistence;

public class MyDbContextFactory(IDbContextFactory<RagkivioContext> contextFactory, IUserProvider userProvider)
{
    internal async Task<RagkivioContext> CreateDbContextAsync(CancellationToken token) {
        var context = await contextFactory.CreateDbContextAsync(token);

        context.SetUserProvider(userProvider);

        return context;
    }
}