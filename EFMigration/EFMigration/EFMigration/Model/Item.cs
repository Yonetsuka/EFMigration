using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EFMigration.Model
{
    [Table("TB_ITEM")]
    public class Item 
    {
        [Key]
        [Column("ID_ITEM")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required, MaxLength(120)]
        [Column("NOME")]
        public string Nome { get; set; }

        [Required, MaxLength(40)]
        [Column("Código")]
        public string codigo { get; set; }
    }
}
