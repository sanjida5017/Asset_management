
using System.ComponentModel.DataAnnotations;
using AssetManagement.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.DataModel
{
    public class Employee
    {
        public string? ApplicationUserId { get; set; } // FK to AspNetUsers.Id


        [Key]
        [Display(Name = "Employee ID")]
        [Remote("IsEmployeeIdUnique", "Employee", ErrorMessage = "Employee ID already exists.")]
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Remote("IsEmailUnique", "Employee", ErrorMessage = "Email already exists.")]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [Remote("IsPhoneUnique", "Employee", ErrorMessage = "Phone number already exists.")]
        public string? Phone { get; set; }

        [Required]
        [Display(Name = "NID")]
        [Remote("IsNidUnique", "Employee", ErrorMessage = "NID already exists.")]
        [NidValidation]
        public string? NID { get; set; }

        [Required]
        public string? Address { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Birthdate")]
        [BirthdateValidation]
        public DateTime Birthdate { get; set; }

        [Required]
        public string? Gender { get; set; }

        [Required]
        public int Age { get; set; }

        public Guid? DepartmentId { get; set; }
        public  Department? Department { get; set; }
       
        [Display(Name = "Designation")]
        public string? JobTitle { get; set; }


        public bool IsActive { get; set; } = true;
    }
}
