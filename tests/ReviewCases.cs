using System;
using System.Collections.Generic;
using System.IO;
using OsuMapping;
class ReviewCases {
 static Beatmap Make(List<string> rows){
    var lines=new List<string>{"osu file format v14","[General]","Mode: 0","[Difficulty]","CircleSize:4","ApproachRate:9","SliderMultiplier:1.4","[TimingPoints]","0,500,4,2,0,70,1,0","[HitObjects]"};
    lines.AddRange(rows);return OsuParser.ParseLines(lines.ToArray(),"test.osu");
 }
 static void Test(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("OK "+msg);}
 public static void Main(){
    var circle=new List<string>();var pile=new List<string>();var loop=new List<string>();
    for(int i=0;i<32;i++){
       double a=i*.26;
       circle.Add(Math.Round(240+130*Math.Cos(a))+","+Math.Round(185+130*Math.Sin(a))+","+(1000+125*i)+",1,0");
       pile.Add("220,180,"+(1000+125*i)+",1,0");
       loop.Add((i%2==0?100:300)+","+(i%4<2?100:300)+","+(1000+250*i)+",1,0");
    }
    var s=Review.Check(Make(circle));
    Test(s.Errors==0 && s.Cost==0,"stream courbe continu");
    var p=Review.Check(Make(pile));
    Test(p.Summary().Contains("pile") && p.Cost==0,"stack signale sans deplacement");
    Test(Review.Check(Make(loop)).Summary().Contains("boucle fixe"),"cycle de quatre cibles");
    Test(Review.Check(Make(new List<string>{"10,20,1000,1,0","45,30,1000,1,0"})).Errors>0,"temps identiques");
    Test(Review.Check(Make(new List<string>{"100,100,1000,2,0,L|240:100,2,140","410,100,2010,1,0"})).Summary().Contains("sortie slider"),"queue apres reverse");
    var m=Make(new List<string>{"100,100,1000,2,0,L|240:100,1,140","410,100,1200,1,0"});
    Test(Review.Check(m).Summary().Contains("occupation"),"slider encore actif");
    Test(Review.Check(Make(new List<string>{"200,180,1000,8,0,2500","110,180,2540,1,0"})).Summary().Contains("reprise spinner"),"reprise trop proche");
 }
}
