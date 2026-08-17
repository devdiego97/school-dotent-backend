using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolPlatform.Application.DTOS.UserDTOs;
using SchoolPlatform.Application.Interfaces;

namespace SchoolPlatform.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;


        public UsersController(IUserService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAllUSers()
        {
            var listaUsers = await _service.GetListAsync();
            return Ok(listaUsers);

        }

        /// <summary>
        /// Retorna um usuário pelo seu Id.
        /// </summary>
        /// <response code="200">Usuário retornado com sucesso</response>
        /// <response code="404">Usuário não encontrado</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _service.getUserIdAsync(id);
            return Ok(user);

        }

        /// <summary>
        /// Cria um novo usuário.
        /// </summary>
        /// <response code="201">Usuário criado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] CreateUserRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _service.AddUserAsync(dto);
            return StatusCode(StatusCodes.Status201Created, user);

        }

        /// <summary>
        /// Deleta um usuário pelo seu Id.
        /// </summary>
        /// <response code="204">Usuário deletado com sucesso</response>
        /// <response code="404">Usuário não encontrado</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUserId(Guid id)
        {
            await _service.DeleteUserAsync(id);
            return NoContent();
        }
    }
}
