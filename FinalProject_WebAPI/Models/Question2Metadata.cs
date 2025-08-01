using System.ComponentModel.DataAnnotations;

namespace FinalProject_WebAPI.Models
{
    public class Question2MetaData
    {       

        //Add  properties to this  from the question parts. 
        [Display(Name = "Question")]
        public string Question { get; set; } = "";

        [Display(Name = "Word 1")]
        public string Q2P1Answer { get; set; } = "";

        [Display(Name = "Word 2")]
        public string Q2P2Answer { get; set; } = "";       

    }
}
