using Microsoft.AspNetCore.Mvc;
using LibraryUserManagementAPI.Models;
using LibraryUserManagementAPI.Dtos;
using LibraryUserManagementAPI.Repositories;
using System;
using System.Linq;

namespace LibraryUserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UsersController(IUserRepository repo)
        {
            _repo = repo;
        }

        // GET api/users
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _repo.GetAll();
            return Ok(users);
        }

        // GET api/users/{id}
        [HttpGet("{id:guid}")]
        public IActionResult Get(Guid id)
        {
            var user = _repo.Get(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // POST api/users
        [HttpPost]
        public IActionResult Create([FromBody] UserCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = _repo.GetAll().Any(u => string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase));
            if (exists)
                return Conflict(new { message = "A user with the same email already exists." });

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age
            };

            _repo.Create(user);

            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        // PUT api/users/{id}
        [HttpPut("{id:guid}")]
        public IActionResult Update(Guid id, [FromBody] UserUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = _repo.Get(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Age = dto.Age;

            var updated = _repo.Update(existing);
            if (!updated) return StatusCode(500, "Could not update user.");

            return NoContent();
        }

        // DELETE api/users/{id}
        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            var existing = _repo.Get(id);
            if (existing == null) return NotFound();

            var deleted = _repo.Delete(id);
            if (!deleted) return StatusCode(500, "Could not delete user.");

            return NoContent();
        }
    }
}
