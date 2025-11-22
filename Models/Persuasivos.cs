using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("persuasivos")]
public class Persuasivos
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("identify_key")]
    public int IdentifyKey {get; set;} 

    [Required]
    [Column("caso_key")]
    public int CasoKey {get; set;}

    [Required]
    [StringLength(10)]
    [Column("schema_origen")]
    public string SchemaOrigen {get; set;}

    [Required]
    [StringLength(100)]
    [Column("nombre_persuasivo")]
    public string NombrePersuasivo {get; set;}

    [Required]
    [Column("key_contacto")]
    public int KeyContacto {get; set;}

    [Required]
    [Column("responsable_key")]
    public Guid ResponsableKey {get; set;}

    [Required]
    [Column("estado_key")]
    public int EstadoKey {get; set;}

    [Required]
    [Column("fecha_creación")]
    public DateTime FechaCreación{get; set;}

}