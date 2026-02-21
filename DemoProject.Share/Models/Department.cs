namespace DemoProject.Share.Models;

public class Department
{
    [Key]
    [Required(ErrorMessage = "Mã khoa không được để trống")]
    [StringLength(10, ErrorMessage = "Mã khoa tối đa 10 ký tự")]
    public string DepartmentId { get; set; } = string.Empty;
    
    
    [Required(ErrorMessage = "Tên khoa không được để trống")]
    [StringLength(100, ErrorMessage = "Tên khoa tối đa 100 ký tự")]
    public string DepartmentName { get; set; } = string.Empty;
    

    public Department() { }

    public Department(string departmentId, string departmentName)
    {
        DepartmentId = departmentId;
        DepartmentName = departmentName;
    }
}