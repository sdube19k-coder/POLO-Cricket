using System;
using Point = Polo.Cricket.FieldPlay.Point;

namespace Polo.Cricket
{
    /// <summary>Immutable between deliveries. The captain sees completed balls only.
    /// Cover, straight and pull protection decay independently as the batter changes sides.</summary>
    public sealed class FieldSetting
    {
        public readonly Point[] Spots;
        readonly double[] heat = new double[3];
        public readonly string Focus, Tactic;
        public FieldSetting()
        {
            Spots=(Point[])FieldPlay.Positions.Clone();
            Focus="BALANCED";
            Tactic="STANDARD";
        }

        public FieldSetting(FieldSetting previous,QuickOver game) : this()
        {
            int favourite=0;
            for(int i=0;i<3;i++)
            {
                double weight=game.Wicket?.26:.71;
                heat[i]=previous.heat[i]*weight;
                if(game.Play!=null && !game.Wicket && (int)game.Ball.Shot==i)
                    heat[i]+=1+game.LastRuns*.36;
                if(heat[i]>heat[favourite]) favourite=i;
            }

            int left=game.Limit-game.Balls, need=game.Target-game.Runs;
            bool squeeze=game.Target>0 && need<=left*1.5;
            bool defend=!squeeze && (left<=2 || (game.Target>0 && need>left*2.5) ||
                (game.Balls>=3 && game.Runs>=game.Balls*3));
            bool attack=!defend && !squeeze && (game.Wicket || game.Wickets>=7);
            Tactic=squeeze?"STOP SINGLES":defend?"DEEP FIELD":attack?"ATTACK":"STANDARD";
            if(heat[favourite]>=1)
                Focus=favourite==0?"STRAIGHT":favourite==1?"COVER":"LEG SIDE";

            // Move the ring in to save singles, or spread the outer field to protect the rope.
            // The keeper stays behind the stumps. Z=9.38 is the centre of this oval.
            for(int i=0;i<9;i++)
            {
                Point p=Spots[i];
                double x=p.X,z=p.Z;
                if(i>=3)
                {
                    double scale=squeeze?.77:defend?1.20:attack?.90:1;
                    x*=scale;
                    z=9.38+(z-9.38)*scale;
                }
                else if(squeeze || attack) { x*=.90; z*=.90; }

                double bias=Math.Min(1,heat[favourite]/3.6);
                if(i==favourite)
                {
                    // Shade the inside ring across the likely line of a repeat shot.
                    x+=bias*(i==0?1.1:i==1?-.8:.35);
                    z+=bias*(i==0?.55:i==1?1.7:1.9);
                }
                if(i==3+favourite)
                {
                    x+=bias*(i==3?-1.55:i==4?-2.3:1.5);
                    z+=bias*(i==3?2:i==4?1.9:-3.8);
                }
                if(i==8 && favourite!=0) x+=bias*(favourite==1?5:-5);
                double radius=Math.Sqrt(x*x+(z-9.38)*(z-9.38));
                double clamp=Math.Min(1,27.3/Math.Max(.01,radius));
                Point goal=new Point(x*clamp,0,9.38+(z-9.38)*clamp);
                Point start=previous.Spots[i];
                Spots[i]=Blend(start,goal,Math.Min(1,3.4/Math.Max(.01,start.Distance(goal))));
            }
        }

        public static Point Blend(Point a,Point b,double t) =>
            new Point(a.X+(b.X-a.X)*t,0,a.Z+(b.Z-a.Z)*t);
    }
}
