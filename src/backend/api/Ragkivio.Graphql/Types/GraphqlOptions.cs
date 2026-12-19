namespace Ragkivio.Graphql.Types;

using HotChocolate.Types.Pagination;

public static class GraphqlOptions
{
    public static readonly PagingOptions DefaultPaggingOptions = new PagingOptions()
    {
        DefaultPageSize = 25,
        MaxPageSize = 100,
        IncludeTotalCount = true,
        AllowBackwardPagination = true,
    };
}