using System.ComponentModel.DataAnnotations;

namespace T2_Medina_Jesus.Models
{
    public class Distribuidor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del distribuidor es obligatorio.")]
        [Display(Name = "Nombre del Distribuidor")]
        public string NombreDistribuidor { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [Display(Name = "Razón Social")]
        public string RazonSocial { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [DataType(DataType.PhoneNumber)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El año de inicio de operación es obligatorio.")]
        [Range(1900, 3000, ErrorMessage = "El año debe estar entre 1900 y 3000.")]
        [Display(Name = "Año Inicio Operación")]
        public int AnioInicioOperacion { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio.")]
        public string Contacto { get; set; }
    }
}
