using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolPlatform.Application.DTOS.SchoolDTOs;
using SchoolPlatform.Application.Interfaces;

namespace SchoolPlatform.Api.Controllers
{
    [Route("api/schools")]
    [ApiController]
    public class SchoolController : ControllerBase
    {

        private readonly ISchoolService _service;

        public SchoolController(ISchoolService service) => _service = service;


        /// <summary>
        /// retorna uma lista de escolas
        /// </summary>
        /// <response code="200">Lista Retornada com Sucesso</response>
        /// /// <response code="500">Ocorreu um erro interno no servidor.</response>
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<SchoolResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAllSchools()
        {
            var list = await _service.GetListAsync();
            return Ok(list);
        }


        /// <summary>
        /// Retorna uma escola pelo seu Id
        /// </summary>
        /// <param name="id">Identificador da escola</param>
        /// <response code="200">Escola Retornada com Sucesso</response>
        /// <response code="404">Escola Não Encontrada</response>
        /// /// <response code="500">Ocorreu um erro interno no servidor</response>
        [Produces("application/json")]
        [ProducesResponseType(typeof(SchoolResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetIdSchool([FromRoute] Guid id)
        {
            var school = await _service.GetAsync(id);
            return Ok(school);
        }

        /// <summary>
        /// Cria uma nova Escola
        /// </summary>
        /// <param name="dto">Dados para criação de nova escola</param>
        /// <response code="201">Escola criada com sucesso</response>
        /// <response code="404">Dados inválidos</response>
        /// /// <response code="500">Ocorreu um erro interno no servidor</response>
        [Produces("application/json")]
        [ProducesResponseType(typeof(SchoolResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost]
        public async Task<IActionResult> AddSchool([FromBody] SchoolRequestCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var school = await _service.AddSchoolAsync(dto);
            return StatusCode(StatusCodes.Status201Created, school);

        }
        /// <summary>
        /// Atualiza uma nova Escola
        /// </summary>
        /// /// <param name="id">Identificador da escola</param>
        /// <param name="dto">Dados para atualizar uma escola</param>
        /// <response code="201">Escola atualizada com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// /// <response code="404">Escola não encontrada</response>
        /// /// <response code="500">Ocorreu um erro interno no servidor</response>
        [Produces("application/json")]
        [ProducesResponseType(typeof(SchoolResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> UpdateSchool([FromRoute] Guid id,[FromBody] SchoolRequestUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var school = await _service.UpdateAsync(id,dto);
            return StatusCode(StatusCodes.Status200OK, school);

        }

        ///  <summary>
        /// Deleta uma  Escola
        /// </summary>
        /// <param name="id">Identificador da escola</param>
        /// <response code="200">Escola deletada com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="404">Escola não encontrada</response>
        /// <response code="500">Ocorreu um erro interno no servidor</response>
        [Produces("application/json")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteSchool([FromRoute] Guid id)
        {
            await _service.RemoveAsync(id);
            return StatusCode(StatusCodes.Status200OK, "Escola deletada com sucesso");

        }


    }
}
