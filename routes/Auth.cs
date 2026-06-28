using UserAuth.DTOs;
using UserAuth.Services;

namespace UserAuth.Routes
{
    public static class AuthRoutes
    {
        public static void MapAuthRoutes(this WebApplication app)
        {
            var AuthUserGroup = app.MapGroup("/api/User").WithTags("authUser");

            AuthUserGroup.MapGet("",(IUserService svc) => svc.GetAll()).Produces<IEnumerable<ResponseUser>>(200).WithName("GetUsers").WithTags("authUser");

            AuthUserGroup.MapGet("/{id:int}", (int id ,IUserService svc)=>svc.GetById(id)).Produces<ResponseUser>(200).WithName("GetUser").WithTags("authUser");

            AuthUserGroup.MapPost("",(RequestUser req,IUserService svc)=> svc.Create(req)).Accepts<RequestUser>("application/json")
            .Produces<ResponseUser>(201).Produces(409).Produces(400).WithName("CreateUser").WithTags("authUser");

            AuthUserGroup.MapPut("/{id:int}",(int id ,UpdateUser req ,IUserService svc)=>svc.Update(id,req)).Produces<ResponseUser>(200)
            .Produces<ResponseUser>(400).Produces<ResponseUser>(409).WithName("UpdateUser").WithTags("authUser");

            AuthUserGroup.MapPatch("/{id:int}",(int id ,UpdateUser req ,IUserService svc)=>svc.Update(id,req)).Produces<ResponseUser>(200)
            .Produces<ResponseUser>(400).Produces<ResponseUser>(409).WithName("PatchUser").WithTags("authUser");

            AuthUserGroup.MapDelete("/{id:int}", (int id, IUserService svc) =>svc.Delete(id)).Produces(204)
            .Produces(404).WithName("DeleteUser").WithTags("authUser");


        }
    }
}