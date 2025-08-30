using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leccion_CarmenQuijije.Models
{
    [Table("EMPLEADO")]
    public class Empleado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int id { get; set; }

        [Required]
        [Column("CEDULA")]
        public string cedula { get; set; }

        [Required]
        [Column("NOMBRE")]
        [MaxLength(100)]
        public string nombre { get; set; }

        [Required]
        [Column("APELLIDO")]
        [MaxLength(100)]
        public string apellido { get; set; }

        [Required]
        [Column("CARGO")]
        public string cargo { get; set; }

        [Required]
        [Column("SALARIO")]
        public decimal salario { get; set; }

        [Required]
        [Column("FECHA_INGRESO")]
        public DateTime fecha_ingreso { get; set; }

        [Required]
        [Column("ANTIGUEDAD")]
        public int antiguedad { get; set; }

        

        public Empleado(string cedula, string nombre, string apellido, string cargo, decimal salario, DateTime fecha_ingreso, int antiguedad)
        {            
            this.cedula = cedula;
            this.nombre = nombre;
            this.apellido = apellido;
            this.cargo = cargo;
            this.salario = salario;
            this.fecha_ingreso = fecha_ingreso;
            this.antiguedad = antiguedad;
           
        }

        public void Imprimir()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Apellido: {apellido}");
            Console.WriteLine($"Cargo: {cargo}");
            Console.WriteLine($"Salario: {salario}");
            Console.WriteLine($"Fecha de Ingreso: {fecha_ingreso.ToShortDateString()}");
            Console.WriteLine($"Antiguedad: {antiguedad} años");
           
        }

    }
}
