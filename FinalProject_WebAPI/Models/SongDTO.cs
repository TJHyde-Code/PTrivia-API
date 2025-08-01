using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(SongMetaData))]
    public class SongDTO
    {
        public int ID { get; set; }        
       
        public string Question { get; set; } = "";

       
        public string SongAnswer { get; set; } = "";

        //Navigation
        public int MasterAnswerID { get; set; }
        public MasterAnswerDTO? MasterAnswers { get; set; }
    }
}
