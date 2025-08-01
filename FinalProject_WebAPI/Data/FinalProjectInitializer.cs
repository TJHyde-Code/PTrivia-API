using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using Microsoft.EntityFrameworkCore;
using FinalProject_WebAPI.Models;

namespace FinalProject_WebAPI.Data
{
    public static class FinalProjectInitializer
    {
        public static void Initializer(IServiceProvider serviceProvider, bool DeleteDatabase = false, bool UseMigrations = true, bool SeedSampleData = true)
        {
            using (var context = new FinalProjectContext(serviceProvider.GetRequiredService<DbContextOptions<FinalProjectContext>>()))
            {
                #region Pepare the Database
                try
                {
                    if (DeleteDatabase || !context.Database.CanConnect())
                    {
                        context.Database.EnsureDeleted();//Clear existing version
                        if (UseMigrations)
                        {
                            context.Database.Migrate();
                        }
                        else
                        {
                            context.Database.EnsureCreated();//Create and update using models.
                        }


                        //Triggers if adding for concurrency control.
                    }
                    else
                    {
                        if (UseMigrations)
                        {
                            context.Database.Migrate();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.GetBaseException().Message);
                }
                #endregion

                #region Seed Sample Data
                if (SeedSampleData)
                {
                    try
                    {

                        //MasterAnswer ID => Type relationship
                        if (!context.MasterAnswers.Any())
                        {
                            context.MasterAnswers.AddRange(
                                new MasterAnswer { ID = 1, Type = "three-word" },
                                new MasterAnswer { ID = 2, Type = "two-word" },
                                new MasterAnswer { ID = 3, Type = "one-word" },                               
                                new MasterAnswer { ID = 5, Type = "lead-up" },
                                new MasterAnswer { ID = 6, Type = "proposal" },
                                new MasterAnswer { ID = 7, Type = "songs"}
                            );
                            context.SaveChanges();
                        }

                        //Question 1s
                        if (!context.Question1s.Any())
                        {
                            context.Question1s.AddRange(
                            new Question1
                            {
                                MasterAnswerID = 1,
                                Question = "This common first date activity combines friendly competition and often alchohol",
                                Q1P1Answer = "Game",
                                Q1P2Answer = "of",
                                Q1P3Answer = "Pool"                                
                            },                            
                            new Question1
                            {
                                MasterAnswerID = 1,
                                Question = "Critical Role is comprised of what?",
                                Q1P1Answer = "Nerdy",
                                Q1P2Answer = "Ass",
                                Q1P3Answer = "Voice-Actors"
                            },
                            new Question1
                            {
                                MasterAnswerID = 1,
                                Question = "This health elective course at Niagara College focuses on well-being and meditation",
                                Q1P1Answer = "Pursuit",
                                Q1P2Answer = "of",
                                Q1P3Answer = "Happiness"
                            }
                            );
                            context.SaveChanges();
                        }
                        //Question 2s
                        if (!context.Question2s.Any())
                        {
                            context.Question2s.AddRange(
                                new Question2
                                {
                                    MasterAnswerID = 2,
                                    Question = "This fuzzy critter was the most feared thing in Monty Python's Quest for the Holy Grail",
                                   Q2P1Answer = "White",
                                   Q2P2Answer = "Rabbit"
                                },
                                new Question2
                                {
                                    MasterAnswerID = 2,
                                    Question = "This Avicii song with the lyrics \n " +
                                    "'It's our time for everthing and I call you'",
                                    Q2P1Answer = "Dear",
                                    Q2P2Answer = "Boy"
                                },
                                new Question2
                                {
                                    MasterAnswerID = 2,
                                    Question = "A dinner and show venue with horses, knights, birds and funky paper crowns",
                                    Q2P1Answer = "Medieval",
                                    Q2P2Answer = "Times"
                                },
                                new Question2
                                {
                                    MasterAnswerID = 2,
                                    Question = "A Gothic movie about love and revenge",
                                    Q2P1Answer = "The",
                                    Q2P2Answer = "Crow"
                                },
                                new Question2
                                {
                                    MasterAnswerID = 2,
                                    Question = "This guilty pleasure of men and women is most often consumed in October",
                                    Q2P1Answer = "Pumpkin",
                                    Q2P2Answer = "Spice"
                                }); 
                            context.SaveChanges();
                        }

                        //Question 3s
                        if (!context.Question3s.Any())
                        {
                            context.Question3s.AddRange(
                                new Question3
                                {
                                    MasterAnswerID = 3,
                                    Question = "This 80's musical features a goblin king and child abduction",
                                    Q3P1Answer = "Labyrinth"
                                },
                                new Question3
                                {
                                    MasterAnswerID = 3,
                                    Question = "A musical featuring the struggles of queer bohemians",
                                    Q3P1Answer = "Rent"
                                },
                                new Question3
                                {
                                    MasterAnswerID = 3,
                                    Question = "This brewed beverage has a knack for removing headaches, likely due to addiction",
                                    Q3P1Answer = "Coffee"
                                },
                                new Question3
                                {
                                    MasterAnswerID = 3,
                                    Question = "This nordic country was neutral in many wars and is a dream destination for many millenials due to it's social programs",
                                    Q3P1Answer = "Switzerland"
                                },
                                new Question3
                                {
                                    MasterAnswerID = 3,
                                    Question = "This abbreviated three-letter name for a hands on physio-therapist",
                                    Q3P1Answer = "RMT"
                                }
                                );
                            context.SaveChanges();
                        }

                        //Songs
                        if (!context.Songs.Any())
                        {
                            context.Songs.AddRange(
                                new Song
                                {
                                    MasterAnswerID = 7,
                                    Question = "525 600 minutes is sang by the cast in this broadway musical",
                                    SongAnswer= "Rent"
                                },
                                new Song
                                {
                                    MasterAnswerID= 7,
                                    Question = "This irresistable ear-worm of a song is apparently about maybe calling somebody you just met :)",
                                    SongAnswer = "Call me Maybe"
                                },
                                new Song
                                {
                                    MasterAnswerID = 7,
                                    Question = "This Ontario based screamo band hit explosive popularity in the late 90's and early 2000's",
                                    SongAnswer= "Alexis on Fire"
                                },
                                new Song
                                {
                                    MasterAnswerID = 7,
                                    Question = "A Markus Schulz song about love being destined",
                                    SongAnswer = "Destiny"

                                },
                                new Song
                                {
                                    MasterAnswerID = 7,
                                    Question = "This song was the theme for a rare Nicolas Cage romance, City of Angels",
                                    SongAnswer = "Iris"
                                });
                            context.SaveChanges();
                        }

                        //Question 5s
                        if (!context.Question5s.Any())
                        {
                            context.Question5s.AddRange(
                                new Question5
                                {   MasterAnswerID = 5,
                                    Question = "In the vast world of the Wheel of Time, this four word phrase is considered the most romantic by it's readers",
                                    Q5P1Answer = "Shade",
                                    Q5P2Answer = "of",
                                    Q5P3Answer = "my",
                                    Q5P4Answer = "heart"
                                });
                            context.SaveChanges();
                        }

                        //Proposal
                        if (!context.Proposals.Any())
                        {
                            context.Proposals.AddRange(
                                new Proposal
                                {
                                    MasterAnswerID = 6,
                                    Question = "Words you've been waiting to hear from me for at least 3 years",
                                    ProposalP1 = "Will",
                                    ProposalP2 = "you",
                                    ProposalP3 = "marry",
                                    ProposalP4 = "me"
                                });
                            context.SaveChanges();
                        }

                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.GetBaseException().Message );
                    }
                }
                #endregion


            }//Using
        }//Constructor
    }//Class
}//Namespace
