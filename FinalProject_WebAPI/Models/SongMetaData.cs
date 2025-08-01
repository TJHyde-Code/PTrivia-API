using System.ComponentModel.DataAnnotations;

namespace FinalProject_WebAPI.Models
{
    public class SongMetaData
    {
        //public int ID { get; set; }

        //string to hold the actual question
        [Display(Name = "Question")]
        public string Question { get; set; } = "";

        [Display(Name = "Song Answer")]
        public string SongAnswer { get; set; } = "";

        //Navigation
        //public int MasterAnswerID { get; set; }
        //public MasterAnswer? MasterAnswers { get; set; }
    }
}
