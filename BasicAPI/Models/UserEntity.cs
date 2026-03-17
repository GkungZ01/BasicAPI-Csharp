using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasicAPI.Models;

public partial class UserEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int id { get; set; }

    [Required (ErrorMessage = "Username is required.")]
    [Column("username")]
    public string username { get; set; } = string.Empty;

    [Required (ErrorMessage = "Password is required.")]
    [Column("password")]
    public string password { get; set; } = string.Empty;

    [Column("role")]
    public string role { get; set; } = string.Empty;
}