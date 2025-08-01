using System.ComponentModel.DataAnnotations;

namespace FinalProject_WebAPI.Models
{
    public class Question3MetaData  
    {
        

        [Display(Name = "Question")]
        public string Question { get; set; } = "";

        [Display(Name = "Word 1")]
        public string Q3P1Answer { get; set; } = "";

        
       
    }
}
