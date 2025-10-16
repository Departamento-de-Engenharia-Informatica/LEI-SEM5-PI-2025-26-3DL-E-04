// Crea este nuevo archivo en /Models/Qualification.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PortManagement.Models
{
    // DTO para exponer las cualificaciones en las respuestas de la API
    public class QualificationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    // Entidad de dominio que se mapea a la tabla de la base de datos
    public class Qualification
    {
        public Guid Id { get; set; }
        public string Code { get; set; } // e.g., "STS-OP"
        
        [Required]
        public string Name { get; set; } // e.g., "STS Crane Operator"
    }
}