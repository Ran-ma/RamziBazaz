using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IRepository<User> _repo;
    private readonly IMapper _mapper;

    public UsersController(IRepository<User> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // =========================
    // GET: api/users
    // =========================
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UserDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserDto>>>> GetAll()
    {
        var users = await _repo.GetAllAsync();
        var dtoList = _mapper.Map<List<UserDto>>(users);

        // IMPORTANT: UserDto should NOT contain Password in output.
        // If your UserDto contains Password property, ignore it in AutoMapper mapping for output.

        return Ok(ApiResponse<IReadOnlyList<UserDto>>.Ok(dtoList));
    }

    // =========================
    // GET: api/users/{id}
    // =========================
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(Guid id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            return NotFound(ApiResponse<object>.Fail("User not found", "NOT_FOUND"));

        var dto = _mapper.Map<UserDto>(user); // ✅ fixed (was CityDto)
        return Ok(ApiResponse<UserDto>.Ok(dto));
    }

    // =========================
    // POST: api/users
    // =========================
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Add([FromBody] UserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(ApiResponse<object>.Fail("Email is required.", "EMAIL_REQUIRED"));

        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
            return BadRequest(ApiResponse<object>.Fail("Password is required and must be at least 6 characters.", "PASSWORD_INVALID"));

        var user = _mapper.Map<User>(dto);

        // ✅ ensure normalize email
        user.Email = dto.Email.Trim().ToLowerInvariant();

        // ✅ hash password (do not store plain text)
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var created = await _repo.AddAsync(user);

        // Return safe DTO (no password)
        var createdDto = _mapper.Map<UserDto>(created);
        createdDto.Password = null; // just in case UserDto contains Password

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<UserDto>.Ok(createdDto, "User created successfully")
        );
    }

    // =========================
    // PUT: api/users/{id}
    // =========================
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(Guid id, [FromBody] UserDto dto)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            return NotFound(ApiResponse<object>.Fail("User not found", "NOT_FOUND"));

        dto.Id = id;

        // IMPORTANT:
        // Don't allow password updates here unless you explicitly support it.
        // So we map fields but keep PasswordHash as-is.
        var existingHash = user.PasswordHash;

        _mapper.Map(dto, user);

        user.PasswordHash = existingHash; // ✅ protect password hash

        // (optional) normalize email if updated
        if (!string.IsNullOrWhiteSpace(user.Email))
            user.Email = user.Email.Trim().ToLowerInvariant();

        await _repo.UpdateAsync(user);

        var updatedDto = _mapper.Map<UserDto>(user);
        updatedDto.Password = null;

        return Ok(ApiResponse<UserDto>.Ok(updatedDto, "User updated successfully"));
    }

    // =========================
    // DELETE: api/users/{id} (soft delete)
    // =========================
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var deleted = await _repo.SoftDeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("User not found", "NOT_FOUND"));

        return Ok(ApiResponse<object>.Ok(null, "User deleted successfully"));
    }
}
