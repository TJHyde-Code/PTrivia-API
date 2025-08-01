using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(Proposal))]
    public class ProposalDTO
    {
        public int ID { get; set; }

       
        public string Question { get; set; } = "";

        
        public string ProposalP1 { get; set; } = "";

        
        public string ProposalP2 { get; set; } = "";

        
        public string ProposalP3 { get; set; } = "";

        
        public string ProposalP4 { get; set; } = "";

        //Navigation
        public int MasterAnswerID { get; set; }
        public MasterAnswerDTO? MasterAnswers { get; set; }
    }
}
