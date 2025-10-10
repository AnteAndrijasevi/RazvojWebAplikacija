using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class EditReviewViewModel : AddReviewViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Datum kreiranja")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Status odobrenja")]
        public bool IsApproved { get; set; }
    }
}