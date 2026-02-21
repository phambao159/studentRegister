namespace DemoProject.Share;

public static class FileConfig
{
    public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };
    public static readonly long MaxFileSize = 5 * 1024 * 1024; // 5MB
    public static readonly string MaxFileSizeMessage = "5MB";

    public static (bool IsValid, string Message) ValidateFile(string fileName, long fileSize)
    {
        if (fileSize > MaxFileSize)
        {
            return (false, $"File quá lớn. Tối đa cho phép là {MaxFileSizeMessage}.");
        }

        var extension = Path.GetExtension(fileName).ToLower();
        if (!AllowedImageExtensions.Contains(extension))
        {
            return (false, $"Định dạng {extension} không hợp lệ. Chỉ chấp nhận: {string.Join(", ", AllowedImageExtensions)}.");
        }

        return (true, "Hợp lệ");
    }
}