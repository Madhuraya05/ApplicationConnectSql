using ApplicationConnectSql.DTOs;
using ApplicationConnectSql.Models;
using ApplicationConnectSql.Repositories.Interfaces;
using ApplicationConnectSql.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApplicationConnectSql.Controllers
{
    
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SchoolDbContext context;
        private readonly IPasswordService passwordService;
        private readonly UserResponseDto userResponseDto;
        private readonly IUserRepository userRepo;
        private readonly IJwtService jwtService;

        public AuthController(SchoolDbContext context, IPasswordService passwordService,IUserRepository userRepository,IJwtService jwtService)
        {
            this.context = context;
            this.passwordService = passwordService;
            this.userRepo = userRepository;
            this.jwtService = jwtService;
        }

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var redirectUrl = Url.Action(nameof(GoogleResponse));
            var properties = new AuthenticationProperties
            {
                RedirectUri = redirectUrl
            };
            properties.Items["prompt"] = "select_account";

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }


        [HttpGet("google-response")]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

            if (!result.Succeeded)
                return Unauthorized("Google authentication failed");

            var email = result.Principal.FindFirstValue(ClaimTypes.Email);
            var name = result.Principal.FindFirstValue(ClaimTypes.Name);

            if (email == null)
                return Unauthorized("Email not received from Google");

            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                user = new User
                {
                    Email = email,
                    PasswordHash = null,
                    Role="User"
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();
            }

            var token = jwtService.GenerateToken(user);
            return Redirect($"http://localhost:5173/auth/callback?token={token}");
            //return Ok( new
            //    {
            //        token,
            //        email,
            //        name
            //    });
        }
        // JWT is used for stateless API authorization, cookies are used for OAuth sign-in state, and Google authentication issues an external identity which is then converted into a JWT for API access.
        
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto registerRequestDto)
        {
            if (await userRepo.CheckUser(registerRequestDto))
                return BadRequest("Email already exist");

            var user = new User
            {
                Email = registerRequestDto.Email,
                PasswordHash = passwordService.Hash(registerRequestDto.Password)
            };

            userRepo.AddUser(user);
            await context.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto loginRequestDto)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Email == loginRequestDto.Email);

            if (user == null)
                return Unauthorized("Invalid credentials");

            if (!passwordService.Verify(loginRequestDto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = jwtService.GenerateToken(user);

            return Ok(new { token });
        }


        [HttpGet("all/user")]
        public IActionResult GetUser()
        {
            var users = context.Users.ToList()
                .Select(s=>new UserResponseDto
                {
                Id=s.Id,
                Email=s.Email,
                Role=s.Role,
                })
                .ToList();

            return Ok(users);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("create/user")]
        public async Task<IActionResult> CreateUser([FromBody] UserRequestDto userRequest) 
        {
            if (await context.Users.AnyAsync(u => u.Email == userRequest.Email))
                return BadRequest("User already there");

            var user = new User
            {
                Email= userRequest.Email,
                Role= userRequest.Role,
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            var userdto = new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
            };
            return Ok(userdto);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("/get/user/{id}")]
        public async Task<IActionResult> getInUser(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null) return NotFound();
            var userdto = new UserResponseDto
                   {
                    Id = user.Id,
                    Email = user.Email,
                    Role = user.Role,
                    photoUrl = user.PhotoUrl,
                    };

            return Ok(userdto);
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateUser(int id,string role)
        {
            var UserD = await context.Users.FindAsync(id);
            if (UserD == null) return NotFound();

            UserD.Role = role;
            context.Update(UserD);
            await context.SaveChangesAsync();
            return Ok("user updated ");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("user/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null) return NotFound();

            context.Users.Remove(user);
            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("upload-photo/{id}")]
        public async Task<IActionResult> UploadPhoto(int id,IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");
            
            if (!file.ContentType.StartsWith("image/"))
                return BadRequest("Only image files are allowed");

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("Image too large (max 5MB)");

            var user = await context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var stream = new FileStream(filePath,FileMode.Create))
            {
                await file.CopyToAsync(stream);
            };

            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{uniqueFileName}";

            user.PhotoUrl = fileUrl;
            await context.SaveChangesAsync();

            return Ok(new { photoUrl = fileUrl });
        }
        [HttpPost("upload-file")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/files");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/files/{uniqueFileName}";

            return Ok(new
            {
                fileName = file.FileName,
                fileUrl = fileUrl
            });
        }

        [HttpGet("files")]
        public IActionResult GetAllFiles()
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/files");

            if (!Directory.Exists(folderPath))
                return Ok(new List<object>());

            var files = Directory.GetFiles(folderPath)
                .Select(filePath =>
                {
                    var fileName = Path.GetFileName(filePath);
                    var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/files/{fileName}";

                    return new
                    {
                        fileName,
                        fileUrl
                    };
                })
                .ToList();

            return Ok(files);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("upload-files")]
        public async Task<IActionResult> UploadFileRole(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("no file upload");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "ProtectedFiles");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            var uniquefileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniquefileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return Ok( new
                {
                    fileName = file.FileName,
                    storedName = uniquefileName
                }
                );

        }

        [Authorize]
        [HttpGet("download/{fileName}")]
        public async Task<IActionResult> DownloadFile(string fileName)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "ProtectedFiles");

            var filePath = Path.Combine(folderPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }

            memory.Position = 0;

            return File(memory, "application/octet-stream", fileName); 
        }


    }
} 
