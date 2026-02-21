namespace DemoProject.Share.Models;

public class UniversityDepartment
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Mã trường không được để trống")]
    [StringLength(10, ErrorMessage = "Mã trường tối đa 10 ký tự")]
    public string UniversityId { get; set; } = string.Empty;
    
    [ForeignKey("UniversityId")]
    public University? University { get; set; }

    [Required(ErrorMessage = "Mã khoa không được để trống")]
    [StringLength(10, ErrorMessage = "Mã khoa tối đa 10 ký tự")]
    public string DepartmentId { get; set; } = string.Empty;
    
    [ForeignKey("DepartmentId")]
    public Department? Department { get; set; }
}