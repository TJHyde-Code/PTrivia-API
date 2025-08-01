using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace FinalProject_WebAPI.Models
{
    public class Question5MetaData
    {
       

        [Display(Name = "Question ")]
        public string Question { get; set; } = "";

        [Display(Name = "Word 1")]
        public string Q5P1Answer { get; set; } = "";


        [Display(Name = "Word 2")]
        public string Q5P2Answer { get; set; } = "";

        [Display(Name = "Word 3")]
        public string Q5P3Answer { get; set; } = "";

        [Display(Name = "Word 4")]
        public string Q5P4Answer { get; set; } = "";

        
    }
}
