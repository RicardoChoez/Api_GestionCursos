using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ObjectPool;
using TaskFlowApi.Models;
using TaskFlowApi.Services;

namespace TaskFlowApi.Controllers
{
[ApiController]
   [Route("api/[controller]")]
   public class CursoController: ControllerBase
    {
        private readonly CursoService _cursoService;

        public CursoController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }


        [HttpGet]

        public IActionResult Get()
        {
            return Ok(_cursoService.ObtenerTodos());
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var curso = _cursoService.ObtenerporId(id);

            if(curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }

        [HttpPost]

        public IActionResult Post([FromBody] Curso nuevoCurso)
        {
            var cursoCreado = _cursoService.Agregar(nuevoCurso);
            return Created ("", cursoCreado);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Curso actualizarCurso)
        {
            var cursoActualizado = _cursoService.Actualizar(id, actualizarCurso);

            if(cursoActualizado == null)
            {
                return NotFound();
            }
          
            return Ok (cursoActualizado);
            
        }

        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            var cursoEliminado = _cursoService.Eliminar(id);

            if (cursoEliminado == null)
            {
                return NotFound();
            }

            return Ok (new
            {
                mensaje= "Curso eliminado exitosamente",
                curso = cursoEliminado
            });
        }
    }

}