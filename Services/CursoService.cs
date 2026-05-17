using TaskFlowApi.Models;

namespace TaskFlowApi.Services
{
        public class CursoService
    {
        private readonly List<Curso> cursos = new()
        {
            new Curso { Id = 1, Nombre = "Aula-102", Docente = "Varela Tapia",
            Activo=true},
            new Curso { Id = 2, Nombre = "Aula-103", Docente = "William Ledesma",
            Activo=false},
            new Curso { Id = 3, Nombre = "Aula-202", Docente = "Carmen Rodriguez",
            Activo=false},
        };

        public List<Curso> ObtenerTodos()
        {
            return cursos;
        }

        public Curso? ObtenerporId(int id)
        {
            return cursos.FirstOrDefault(c => c.Id == id);
        }

        public Curso Agregar(Curso nuevoCurso)
        {
            nuevoCurso.Id = cursos.Count + 1;
            cursos.Add(nuevoCurso);
            return nuevoCurso;
        }

        public Curso? Actualizar(int id, Curso actualizarCurso)
        {
           var curso = cursos.FirstOrDefault(c => c.Id == id);

           if(curso == null)
            {
                return null;
            }

            curso.Nombre= actualizarCurso.Nombre;
            return curso;
        }

        public Curso? Eliminar(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);

             if(curso == null)
            {
                return null;
            }

            cursos.Remove(curso);

            return curso;
        }

    }
}
