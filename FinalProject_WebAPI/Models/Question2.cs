using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(Question2MetaData))]
    public class Question2
    {

        public int ID { get; set; }        
        public string Question { get; set; } = "";
        
        public string Q2P1Answer { get; set; } = "";
        
        public string Q2P2Answer { get; set; } = "";

        //Navigation
        public int MasterAnswerID { get; set; }
        public MasterAnswer? MasterAnswers { get; set; }

    }
}
