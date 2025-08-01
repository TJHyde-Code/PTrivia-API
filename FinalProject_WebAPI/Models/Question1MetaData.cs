using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FinalProject_WebAPI.Models
{
    public class Question1MetaData
    {
       

        //string to hold the actual question
        [Display(Name = "Question")]
        public string Question { get; set; } = "";

        [Display(Name ="Word 1")]
        public string Q1P1Answer { get; set; } ="";

        [Display(Name ="Word 2")]
        public string Q1P2Answer { get; set; } ="";

        [Display(Name =" Word 3")]
        public string Q1P3Answer { get;set; } = "";


        //Navigation
        //public int MasterAnswerID { get; set; }
        //public MasterAnswer? MasterAnswers { get; set; }
    }
}
