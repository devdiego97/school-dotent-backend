namespace SchoolPlatform.Api.Eadpoints
{
    public static class UserEadpoints
    {
        public static void MapUserEadpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/users").WithTags("Users"); 


        }

    }
}
