using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_WebAPI.Models
{
    [ModelMetadataType(typeof(MasterAnswerMetaData))]
    public class MasterAnswer
    {
        public int ID { get; set; }
       
        public string Type { get; set; }

        #region 

        public ICollection<Song> Songs { get; set; } = new HashSet<Song>();
        public ICollection<Question1> Question1s { get; set; } = new HashSet<Question1>();
        public ICollection<Question2> Question2s { get; set; } = new HashSet<Question2>();

        public ICollection<Question3> Question3s { get; set;  } = new HashSet<Question3>();       

        public ICollection<Question5> Question5s { get; set; } = new HashSet<Question5>();

        public ICollection<Proposal> Proposals { get; set; } = new HashSet<Proposal>();

        #endregion
    }
}
