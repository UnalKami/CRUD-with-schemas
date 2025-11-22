using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("casos", Schema ="cajica")]
public class CajicaCasos
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("identify_key")]
    public int IdentityKey {get; set;} 

    [Required]
    [StringLength(100)]
    [Column("nombre_empresa")]
    public string NombreEmpresa {get; set;}

    [Required]
    [Column("nit_key")]
    public int NIT {get; set;}

    [Required]
    [StringLength(100)]
    [Column("correo_contacto")]
    public string CorreoContacto{get; set;}

    [Required]
    [Column("key_contacto")]
    public int KeyContacto {get; set;}

    [Required]
    [StringLength(150)]
    [Column("nombre_contacto")]
    public string NombreContacto{get; set;}

    [Required]
    [Column("estado_key")]
    public int EstadoKey{get; set;}

    [Required]
    [Column("responsable_key")]
    public Guid ResponsableKey{get; set;}

    [Required]
    [Column("valor_pago")]
    public int ValorPago{get; set;}
}