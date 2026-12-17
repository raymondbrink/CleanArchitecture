namespace Example.Minimal.API.Company
{
    using Example.Minimal.API.Company.RequestParams;

    public static class CompanyRouteGroupBuilderExtensions
    {
        public static RouteGroupBuilder MapCompanyEndpoints(this RouteGroupBuilder group)
        {
            // Get one page of matching companies.
            group.MapGet("/", GetPagedCompanies())
                .WithSummary("Gets a paged list of companies matching the given parameters.")
                .WithDescription("Returns one page of matching companies.");

            // Get a company by its Id.
            group.MapGet("/{id}", GetCompany())
                .WithSummary("Gets the specified company.")
                .WithDescription("Returns the company with the specified Id.");

            return group;
        }

        private static Func<PagedCompanyRequestParams, Task<IResult>> GetPagedCompanies()
        {
            return async ([AsParameters] PagedCompanyRequestParams request) =>
            {
                return Results.Ok(await request.Query.ExecuteAsync(request));
            };
        }

        private static Func<CompanyRequestParams, Task<IResult>> GetCompany()
        {
            return async ([AsParameters] CompanyRequestParams request) =>
            {
                var company = await request.Query.ExecuteAsync(request.Id);
                return company == null ? Results.NotFound(request.Id) : Results.Ok(company);
            };
        }
    }
}
