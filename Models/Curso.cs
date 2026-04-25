using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Parcial_Pogramacion.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Range(1, int.MaxValue)]
        public int Creditos { get; set; }

        public int CupoMaximo { get; set; }

        public DateTime HorarioInicio { get; set; }
        public DateTime HorarioFin { get; set; }

        public bool Activo { get; set; }

        public ICollection<Matricula> Matriculas { get; set; }
    }
}