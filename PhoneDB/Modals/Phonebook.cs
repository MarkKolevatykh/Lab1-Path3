using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneDB.Modals;

public partial class Phonebook:IEquatable<Phonebook>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [MaxLength(30)]
    public string Lastname { get; set; } = null!;

    [MaxLength(30)]
    public string Name { get; set; } = null!;

    [MaxLength(30)]
    public string? Patronymic { get; set; }

    [MaxLength(60)]
    public string Street { get; set; } = null!;

    [Column(TypeName = "decimal(4, 0)")]
    public int House { get; set; }

    [Column(TypeName = "decimal(4, 0)")]
    public int? Flat { get; set; }

    [Column(TypeName = "char(10)")]
    [StringLength(10, MinimumLength = 10)] // первый параметр - максимальное число символов
    [RegularExpression(@"^\d{10}$")]
    public string? Phone { get; set; }

    public bool Equals(Phonebook? other)
    {
        return !(other is null) &&
                this.Lastname == other.Lastname &&
                this.Name == other.Name &&
                this.Patronymic == other.Patronymic &&
                this.Street == other.Street &&
                this.House == other.House &&
                this.Flat == other.Flat &&
                this.Phone == other.Phone;
    }
}
