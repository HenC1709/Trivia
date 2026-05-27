using System;

namespace Trivia.Scripts.Core
{
    public class UserProfile
    {
        public string Name { get; set; } = null!;
        public int HighScore { get; set; }
        public int TotalGamesPlayed { get; set; }
        
        public UserProfile() { }
        public UserProfile (string name)
        {
            Name = name;
            HighScore = 0;
            TotalGamesPlayed = 0;
        }
        public bool UpdateHighScore(int currentScore)
        {
            TotalGamesPlayed++;
            if (currentScore > HighScore)
            {
                HighScore = currentScore;
                return true; // solo devuelve true si rompe puntaje
            }
            return false;
        }
    }
}