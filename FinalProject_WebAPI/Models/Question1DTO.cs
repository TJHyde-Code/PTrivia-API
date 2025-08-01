using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(Question1MetaData))]
    public class Question1DTO
    {
        public int ID { get; set; }

       
        public string Question { get; set; } = "";

       
        public string Q1P1Answer { get; set; } ="";

       
        public string Q1P2Answer { get; set; } ="";

        
        public string Q1P3Answer { get;set; } = "";


        //Navigation
        public int MasterAnswerID { get; set; }
        public MasterAnswerDTO? MasterAnswers { get; set; }
    }
}
