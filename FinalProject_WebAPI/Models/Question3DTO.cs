using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(Question3MetaData))]
    public class Question3DTO
    {
        public int ID { get; set; }

        
        public string Question { get; set; } = "";

        
        public string Q3P1Answer { get; set; } = "";

        //Navigation
        public int MasterAnswerID { get; set; }
        public MasterAnswerDTO? MasterAnswers { get; set; }
    }
}
