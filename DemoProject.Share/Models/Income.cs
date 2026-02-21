namespace DemoProject.Share.Models;

public class Income
{
    [Key]
    [Required(ErrorMessage = "Mã thu nhập không được để trống")]
    [StringLength(10, ErrorMessage = "Mã thu nhập tối đa 10 ký tự")]
    public string IncomeId { get; set; } = string.Empty; 

    [Required(ErrorMessage = "Khoảng thu nhập không được để trống")]
    [StringLength(50, ErrorMessage = "Thông tin thu nhập tối đa 50 ký tự")]
    public string IncomeRange { get; set; } = string.Empty; 
    
    public Income() { }

    public Income(string incomeId, string incomeRange)
    {
        IncomeId = incomeId;
        IncomeRange = incomeRange;
    }
}