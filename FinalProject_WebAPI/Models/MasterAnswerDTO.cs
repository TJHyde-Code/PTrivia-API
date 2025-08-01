using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(MasterAnswerMetaData))]
    public class MasterAnswerDTO
    {
        public int ID { get; set; }
       
        public string Type { get; set; }

        #region 

        public ICollection<SongDTO>? Songs { get; set; }
        public ICollection<Question1DTO>? Question1s { get; set; } 
        public ICollection<Question2DTO>? Question2s { get; set; }
        public ICollection<Question3DTO>? Question3s { get; set;  }
        public ICollection<Question5DTO>? Question5s { get; set; }
        public ICollection<ProposalDTO>? Proposals { get; set; }

        #endregion
    }
}
