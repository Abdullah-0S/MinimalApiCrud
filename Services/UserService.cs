using AutoMapper;
using UserAuth.Data;
using UserAuth.DTOs;
using UserAuth.models;

namespace UserAuth.Services
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _repo;
        public UserService(IMapper mapper, IUserRepository repo)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<IResult> GetAll()
        {
            var users = _mapper.Map<IEnumerable<ResponseUser>>(await _repo.GetAll());
            if (!users.Any())
                return Results.Ok("No users found.");
                
            return Results.Ok(users);
        }
        public async Task<IResult> GetById(int id)
        {
            var user = await _repo.GetById(id);
            if (user == null )
            {
                return Results.NotFound($"User with id {id} not found");
            }
            return Results.Ok(_mapper.Map<ResponseUser>(user));
        }
        public async Task<IResult> Create(RequestUser req)
        {
            if( await _repo.isNotUniqueUsername(req.Username))
            {
                return Results.Conflict("Username is already taken.");
            }
            if(req.Password.Length < 8 || req.Password.Length > 18)
                return Results.BadRequest("Password must be between 8 and 18 characters");
            
            var user = _mapper.Map<User>(req);
            user.Id =  await _repo.NewUserId();
            user.CreatedAt = DateTime.UtcNow;
            user.LastUpadteAt = user.CreatedAt;
            user.HashedPassword = BCrypt.Net.BCrypt.HashPassword(req.Password);
            
             await _repo.Add(user);
            return Results.Created($"/api/User/{user.Id}",_mapper.Map<ResponseUser>(user));
        }
        public async Task<IResult> Update(int id, UpdateUser req)
        {
            var user = await _repo.GetById(id);
            if(user is null)
                return Results.NotFound($"No user found with id {id}.");

            if(req.Username is not null )
            {
                if(await _repo.isNotUniqueUsername(req.Username))
                    return Results.Conflict("Username is already taken.");
                user.Username = req.Username;
            }
            if(req.Password is not null)
            {
                if(req.Password.Length > 18 || req.Password.Length <8)
                    return Results.BadRequest("Password must be between 8 and 18 characters");
                user.HashedPassword = BCrypt.Net.BCrypt.HashPassword(req.Password);
            }
            user.LastUpadteAt = DateTime.UtcNow;
            await _repo.Update(user);
            return Results.Ok(_mapper.Map<ResponseUser>(user));

        }
        public async Task<IResult> Delete(int id)
        {
            var user =await _repo.GetById(id);
            if(user is null)
            {
                return Results.NotFound($"No user found with id {id}.");
            }

            await _repo.Remove(user);
            return Results.Ok($"User '{user.Username}' deleted successfully.");
        } //Complete endpoint
    }
}     
//         IResult Delete(int id);

        
// app.MapGet("/api/User", (IMapper _mapper) =>
// .Produces<IEnumerable<ResponseUser>>(200)
// .WithName("GetUsers");

// app.MapGet("/api/User/{id:int}", (int id, IMapper _mapper) =>
// }).Produces<ResponseUser>(200).WithName("GetUser");


// app.MapPost("/api/User",(RequestUser req, IMapper _mapper) =>
// .Accepts<RequestUser>("application/json")
// .Produces<ResponseUser>(201)
// .Produces(409)
// .Produces(400)
// .WithName("CreateUser");


// app.MapPut("/api/User/{id:int}",updateUserHandler)
// .Produces<ResponseUser>(200)
// .Produces<ResponseUser>(400)
// .Produces<ResponseUser>(409)
// .WithName("UpdateUser");
// // Same Logic 
// app.MapPatch("/api/User/{id:int}",updateUserHandler)
// .Produces<ResponseUser>(200)
// .Produces<ResponseUser>(400)
// .Produces<ResponseUser>(409)
// .WithName("PatchUser");

// app.MapDelete("/api/User/{id:int}", (int id, IMapper _mapper) =>
// .Produces(204)
// .Produces(404)
// .WithName("DeleteUser");
