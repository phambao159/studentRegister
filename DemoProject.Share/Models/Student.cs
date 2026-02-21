namespace DemoProject.Share.Models;

public class Student
{
    [Key]
    [Required(ErrorMessage = "CCCD là bắt buộc")]
    [StringLength(12, MinimumLength = 12, ErrorMessage = "CCCD phải đúng 12 ký tự")]
    public string Cccd { get; set; } 

    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    public string FullName { get; set; } 

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải là 10 chữ số")]
    public string PhoneNumber { get; set; } 

    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn trường")]
    public string UniversityId { get; set; } 
    public University? University { get; set; }

    public string? DepartmentId { get; set; }
    public Department? Department { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn mức thu nhập")]
    public string IncomeId { get; set; } 
    public Income? Income { get; set; }

    [Required(ErrorMessage = "Vui lòng upload ảnh")]
    public string? FrontCardImage { get; set; }
    
    [Required(ErrorMessage = "Vui lòng upload ảnh")]
    public string? BackCardImage { get; set; }

    public Student() { }

    public Student(string fullName, string cccd, string phoneNumber, string? email, 
        string universityId, string? departmentId, string incomeId, 
        string? frontCardImage, string? backCardImage)
    {
        FullName = fullName;
        Cccd = cccd;
        PhoneNumber = phoneNumber;
        Email = email;
        UniversityId = universityId;
        DepartmentId = departmentId;
        IncomeId = incomeId;
        FrontCardImage = frontCardImage;
        BackCardImage = backCardImage;
    }
}