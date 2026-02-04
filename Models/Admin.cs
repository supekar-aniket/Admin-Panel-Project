using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _30_Admin_Panel_Project.Models;

public partial class Admin
{
    public int Id { get; set; }

    
    public string Name { get; set; } = null!;

    
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;

    
    public string Role { get; set; } = null!;
}
