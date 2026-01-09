using System;

namespace Project_Algorithms
{
    public class AcademicRecord
    {
        public int SerialKey { get; set; }
        public string StudentTitle { get; set; }
        public string Residence { get; set; }
        public double ScoreAlpha { get; set; }
        public double ScoreBeta { get; set; }
        public double FinalMean { get; private set; }
        public string Rank { get; set; }

        public AcademicRecord(int id, string name, string city, double m1, double m2)
        {
            SerialKey = id;
            StudentTitle = name;
            Residence = city;
            ScoreAlpha = m1;
            ScoreBeta = m2;
            FinalMean = (m1 + m2) / 2.0;
            AssignRank();
        }

        public void AssignRank()
        {
            if (FinalMean >= 85) Rank = "Excellent";
            else if (FinalMean >= 65) Rank = "Very Good";
            else if (FinalMean >= 50) Rank = "Good";
            else Rank = "Failed";
        }
    }
}