using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NelsProject.Models;

[Table("project")]
public class Project
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("membercount")]
    public int MemberCount { get; set; }

    [Column("diskusage")]
    public double DiskUsage { get; set; }
}