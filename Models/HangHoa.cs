using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ontap01.Models;

[Table("HangHoa")]
public class HangHoa
{
    [Key]
    public int MaHang { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại hàng.")]
    public int MaLoai { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên hàng.")]
    [StringLength(50)]
    public string TenHang { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập giá.")]
    [Range(typeof(decimal), "100", "5000", ErrorMessage = "Giá phải nằm trong khoảng 100 đến 5000.")]
    [Column(TypeName = "numeric(18,0)")]
    public decimal? Gia { get; set; }

    [StringLength(100)]
    [RegularExpression(@"^[^\\/]+\.(jpg|png|gif|tiff)$", ErrorMessage = "Tên ảnh phải có đuôi .jpg, .png, .gif hoặc .tiff.", MatchTimeoutInMilliseconds = 1000)]
    public string? Anh { get; set; }

    [ForeignKey(nameof(MaLoai))]
    public LoaiHang LoaiHang { get; set; } = null!;
}
