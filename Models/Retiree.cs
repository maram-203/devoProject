using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RetieersManagementDesktop1.Models;

[Index("NationalId", Name = "UQ__Retirees__E9AA321A232338D4", IsUnique = true)]
public partial class Retiree
{
    [Key]
    [Column("RetireeID")]
    public int RetireeId { get; set; }

    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [Column("NationalID")]
    [StringLength(20)]
    public string NationalId { get; set; } = null!;

    [StringLength(50)]
    public string RetirementType { get; set; } = null!;

    public DateOnly RetirementDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MonthlyPension { get; set; }

    public string? Notes { get; set; }

    public int? AddedBy { get; set; }

    [ForeignKey("AddedBy")]
    [InverseProperty("Retirees")]
    public virtual Employee? AddedByNavigation { get; set; }
}
