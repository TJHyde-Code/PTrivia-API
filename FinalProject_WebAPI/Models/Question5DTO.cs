using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(Question5MetaData))]
    public class Question5DTO   
    {
        public int ID {get; set;}
        
        public string Question { get; set; } = "";
       
        public string Q5P1Answer { get; set; } = "";       
        public string Q5P2Answer { get; set; } = "";
       
        public string Q5P3Answer { get; set; } = "";        
        public string Q5P4Answer { get; set; } = "";

        //Navigation
        public int MasterAnswerID { get; set; }
        public MasterAnswerDTO? MasterAnswers { get; set; }
    }
}
