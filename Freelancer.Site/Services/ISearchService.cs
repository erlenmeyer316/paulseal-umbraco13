using Freelancer.Site.Models.Search;

namespace Freelancer.Site.Services;

public interface ISearchService
{
    public SearchResponseModel Search(SearchRequestModel searchRequest);
}