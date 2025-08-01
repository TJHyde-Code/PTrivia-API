using System.ComponentModel.DataAnnotations;

namespace FinalProject_WebAPI.Models
{
    public class ProposalMetaData
    {
       

        [Display(Name = "Question ")]
        public string Question { get; set; } = "";

        [Display(Name ="Word 1")]
        public string ProposalP1 { get; set; } = "";

        [Display(Name = "Word 2")]
        public string ProposalP2 { get; set; } = "";

        [Display(Name = "Word 3")]
        public string ProposalP3 { get; set; } = "";

        [Display(Name = "Word 4")]
        public string ProposalP4 { get; set; } = "";
       
    }
}
