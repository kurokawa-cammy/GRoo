using System.ComponentModel.DataAnnotations;

namespace GRoo.Models
{
    public class RecruitCreateModel
    {
        [Required(ErrorMessage = "タイトルを入力してください。")]
        [Display(Name = "タイトル")]
        public string Title { get; set; }

        [Required(ErrorMessage = "説明を入力してください。")]
        [Display(Name = "説明")]
        public string Description { get; set; }

        [Display(Name = "場所")]
        public string? Location { get; set; }

        [Display(Name = "開催日")]
        [DataType(DataType.Date)]
        public DateTime? EventDate { get; set; }

        [Display(Name = "定員")]
        [Range(1, int.MaxValue, ErrorMessage = "1以上の値を入力してください。")]
        public int? Capacity { get; set; }

        [Display(Name = "連絡先メール")]
        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        public string? ContactEmail { get; set; }
    }
}
