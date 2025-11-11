using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimuladorConsumo.Datos
{
    /// <summary>
    /// Define la entidad Usuario para el inicio de sesión y roles.
    /// </summary>
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(256)] // Espacio para un hash de contraseña
        public string Password { get; set; } // En producción, esto debe ser un HASH

        [Required]
        [StringLength(20)]
        public string Rol { get; set; } // E.g., "Admin", "Usuario"

        // Propiedad de navegación: Un usuario tiene muchos electrodomésticos
        public virtual ICollection<Electrodomestico> Electrodomesticos { get; set; }

        // Propiedad de navegación: Un usuario tiene muchos registros de historial
        public virtual ICollection<HistorialConsumo> HistorialConsumos { get; set; }

        public Usuario()
        {
            Electrodomesticos = new HashSet<Electrodomestico>();
            HistorialConsumos = new HashSet<HistorialConsumo>();
        }
    }

    /// <summary>
    /// Define la entidad Electrodomestico que se mapeará a la base de datos.
    /// Ahora está vinculado a un Usuario.
    /// </summary>
    public class Electrodomestico
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La potencia es obligatoria.")]
        [Range(1, 10000, ErrorMessage = "La potencia debe estar entre 1 y 10000 Watts.")]
        public double PotenciaWatts { get; set; }

        [Required(ErrorMessage = "Las horas de uso diario son obligatorias.")]
        [Range(0.1, 24, ErrorMessage = "Las horas de uso deben estar entre 0.1 y 24.")]
        public double HorasUsoDiario { get; set; }

        [Required(ErrorMessage = "Los días de uso mensual son obligatorios.")]
        [Range(1, 31, ErrorMessage = "Los días de uso deben estar entre 1 y 31.")]
        public int DiasUsoMensual { get; set; }

        /// <summary>
        /// Propiedad calculada. No se almacena en la base de datos.
        /// Fórmula: (Potencia * Horas * Días) / 1000
        /// </summary>
        [NotMapped] // Indica a EF Core que no cree una columna para esta propiedad
        public double ConsumoMensualKwh
        {
            get
            {
                return (PotenciaWatts * HorasUsoDiario * DiasUsoMensual) / 1000.0;
            }
        }

        // Clave foránea para la relación con Usuario
        [Required]
        public int UsuarioId { get; set; }

        // Propiedad de navegación hacia el Usuario dueño
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }
    }

    /// <summary>
    /// Nueva entidad para registrar el historial de cálculos de un usuario.
    /// </summary>
    public class HistorialConsumo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime FechaCalculo { get; set; }

        [Required]
        public double ConsumoTotalCalculadoKwh { get; set; }

        [Required]
        public double CostoTotalEstimado { get; set; }

        // Clave foránea para la relación con Usuario
        [Required]
        public int UsuarioId { get; set; }

        // Propiedad de navegación hacia el Usuario
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }
    }


    /// <summary>
    /// Contexto de la base de datos para Entity Framework Core.
    /// Maneja la conexión y el mapeo de las entidades.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // Define las tablas
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Electrodomestico> Electrodomesticos { get; set; }
        public DbSet<HistorialConsumo> HistorialConsumos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ¡CAMBIO REALIZADO!
            // Usando la cadena de conexión que especificaste.
            // El TrustServerCertificate=True es útil para evitar problemas de SSL en desarrollo local.
            optionsBuilder.UseSqlServer("Server=DESKTOP-D65VBMG;Database=ConsumoEnergeticoDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar la relación entre Usuario y Electrodomestico
            modelBuilder.Entity<Electrodomestico>()
                .HasOne(e => e.Usuario)
                .WithMany(u => u.Electrodomesticos)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade); // Si se borra un usuario, se borran sus electrodomésticos

            // Configurar la relación entre Usuario y HistorialConsumo
            modelBuilder.Entity<HistorialConsumo>()
                .HasOne(h => h.Usuario)
                .WithMany(u => u.HistorialConsumos)
                .HasForeignKey(h => h.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade); // Si se borra un usuario, se borra su historial
        }
    }
}