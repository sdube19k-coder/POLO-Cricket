namespace Polo.Cricket
{
    /// <summary>One scorebook per innings. Copy on resolution keeps old replays independent.</summary>
    public sealed class Scorebook
    {
        public struct Batter
        {
            public string Name;
            public int Runs, Balls, Fours, Sixes;
            public string Dismissal;
            public string Line => $"{Runs} ({Balls})";
            public string StrikeRate => Balls==0?"-":(100.0*Runs/Balls).ToString("F1");
        }

        public struct Bowler
        {
            public string Name;
            public int Runs, Balls, Wickets, Dots;
            public string Overs => $"{Balls/6}.{Balls%6}";
            public string Economy => Balls==0?"-":(6.0*Runs/Balls).ToString("F2");
            public string Figures => $"{Wickets}-{Runs} ({Overs})";
        }

        static readonly string[] BattingOrder = {
            "Turesh Maina", "Vikas Mogli", "Rohan Shetty", "Mahi Dhavan",
            "Yuvin Soni", "Rishi Pantel", "Karan Rahul", "Hardit Pande",
            "Ravi Jadav", "Kulvin Yogi", "Arun Deep"
        };
        static readonly string[] Attack = { "Jassi Bhumra", "Mohan Shami", "Ravi Ashwinay",
            "Bhuvan Kumar", "Yuzi Chavan" };
        Batter[] batters=new Batter[BattingOrder.Length];
        Bowler[] bowlers=new Bowler[Attack.Length];
        int striker, partner=1, next=2, current;
        public int Used => next;
        public int BowlerCount => bowlers.Length;
        public Batter Batting(int i) => batters[i];
        public Bowler Bowling(int i) => bowlers[i];
        public Batter Striker => batters[striker];
        public Batter Partner => batters[partner];
        public Bowler Current => bowlers[current];

        public Scorebook()
        {
            for(int i=0;i<batters.Length;i++) batters[i].Name=BattingOrder[i];
            for(int i=0;i<bowlers.Length;i++) bowlers[i].Name=Attack[i];
        }

        public Scorebook Record(int runs,string dismissal)
        {
            var copy=(Scorebook)MemberwiseClone();
            copy.batters=(Batter[])batters.Clone();
            copy.bowlers=(Bowler[])bowlers.Clone();
            ref Batter bat=ref copy.batters[striker];
            ref Bowler bowl=ref copy.bowlers[current];
            bat.Balls++;
            bat.Runs+=runs;
            if(runs==4) bat.Fours++;
            if(runs==6) bat.Sixes++;
            bat.Dismissal=dismissal;
            bowl.Balls++;
            bowl.Runs+=runs;
            if(runs==0) bowl.Dots++;
            if(dismissal!=null && dismissal!="Run out") bowl.Wickets++;
            return copy;
        }

        // Called only when another legal delivery follows. The game's run-out
        // happens at the keeper's end as the original striker returns for two.
        public Scorebook Next(int runs,bool overComplete)
        {
            var copy=(Scorebook)MemberwiseClone();
            if(Striker.Dismissal!=null) copy.striker=copy.next++;
            else if((runs&1)!=0) copy.Swap();
            if(overComplete)
            {
                copy.Swap();
                copy.current=(current+1)%bowlers.Length;
            }
            return copy;
        }

        void Swap()
        {
            int old=striker;
            striker=partner;
            partner=old;
        }
    }
}
