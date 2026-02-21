namespace DemoProject.Share.Models;

public class University
{
    [Key]
    [Required(ErrorMessage = "Mã trường không được để trống")]
    [StringLength(10, ErrorMessage = "Mã trường tối đa 10 ký tự")]
    public string UniversityId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên trường không được để trống")]
    [StringLength(200, ErrorMessage = "Tên trường tối đa 200 ký tự")]
    public string UniversityName { get; set; } = string.Empty;

    // Quan hệ: Một trường có thể có nhiều Khoa (Dùng cho Entity Framework)
    // public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public University() { }

    public University(string universityId, string universityName)
    {
        UniversityId = universityId;
        UniversityName = universityName;
    }
}