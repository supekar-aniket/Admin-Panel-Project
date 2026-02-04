using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _30_Admin_Panel_Project.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Address { get; set; } = null!;

    [Required]
    public string Role { get; set; } = null!;

    [Required]
    public int Salary { get; set; }
}
