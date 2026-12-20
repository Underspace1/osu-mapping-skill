// C# 5. Separate structural defects from contextual playtest suggestions.
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
namespace OsuMapping {
 public class Review {
    public int Errors, Warnings, Cost;
    public List<string> Lines = new List<string>();
    Dictionary<string,double> last = new Dictionary<string,double>();
    void Flag(double t,string kind,string hint,int weight) {
        if (weight>=10000) Errors++; else Warnings++;
        Cost+=weight;
        double prev;
        if(last.TryGetValue(kind,out prev) && t-prev<600) return;
        last[kind]=t;
        Lines.Add((weight>=10000?"ERREUR ":"REVOIR ")+Math.Round(t)+" ms | "+kind+" | "+hint);
    }
    static bool Outside(Vec v) {return v.X<-.5 || v.X>512.5 || v.Y<-.5 || v.Y>384.5;}
    static double Median(List<double> a) { var b=a.OrderBy(x=>x).ToArray();return b[b.Length/2]; }
    public static Review Check(Beatmap m) {
        var res=new Review();var a=m.Objects;double r=m.Radius;
        double pre=m.AR<=5?1800-120*m.AR:1200-150*(m.AR-5);
        // Compare exceptionally fast snaps with the map's own upper tail.
        var observed=new List<double>();
        for(int i=1;i<a.Count;i++){
            double available=a[i].Time-a[i-1].EndTime;
            if(available>0 && !a[i].IsSpinner && !a[i-1].IsSpinner)
                observed.Add((a[i].Pos-a[i-1].EndPos).Len*1000/available);
        }
        observed.Sort();
        double snapLimit=observed.Count<60?1850:Math.Max(1850,observed[(int)(.95*(observed.Count-1))]*1.35);
        var speeds=new List<double>(); int same=0,stack=0,flat=0;
        if(a.Count==0 || m.Mode!=0 || !m.Timing.Any(x=>x.Uninherited && x.BeatLength>0))
            res.Flag(0,"structure","Verifier mode standard, objets et point rouge.",10000);
        for(int i=0;i<a.Count;i++){
            var o=a[i];double t=o.Time;
            if(Outside(o.Pos))
                res.Flag(t,"terrain","Recentrer la trajectoire, verifier les ancres.",10000);
            if(o.IsSlider && o.Path!=null && o.Path.Any(point=>point.X < -r*.5 || point.X>512+r*.5 || point.Y < -r*.5 || point.Y>384+r*.5))
                res.Flag(t,"courbe en bordure","Verifier la partie visible du corps de slider et sa queue.",4);
            if((o.IsSlider||o.IsSpinner) && (!(o.EndTime>t)||double.IsInfinity(o.EndTime)))
                res.Flag(t,"duree","Corriger longueur, SV ou fin.",10000);
            if(i==0)continue;
            var p=a[i-1];double gap=t-p.EndTime,dt=t-p.Time;
            if(dt<=0)res.Flag(t,"ordre","Deux tetes simultanees ou ordre inverse.",10000);
            else if(gap < -3)res.Flag(t,"occupation","L'objet precedent dure encore "+Math.Round(-gap)+" ms. Raccourcir ou decaler.",10000);
            if(p.IsSpinner && gap<Math.Min(200,p.BeatLength*.5))
                res.Flag(t,"reprise spinner","Laisser le temps de revenir sur la premiere cible.",0);
            if(o.IsSpinner||p.IsSpinner||dt<=0){
                same=stack=flat=0;speeds.Clear();continue;
            }
            double d=(o.Pos-p.EndPos).Len;
            if(gap>=-3 && gap<=40 && d>r*2.7 && p.IsSlider)
                res.Flag(t,"sortie slider","Apres repeats, "+Math.Round(d)+" px en "+Math.Round(gap)+" ms. Rapprocher la sortie.",12);
            if(gap>0 && gap<p.BeatLength*1.6){
                double speed=d*1000/gap;
                if(speeds.Count>=5 && speed>Math.Max(snapLimit,Median(speeds)*3.2) && d>4.2*r)
                    res.Flag(t,"pic local",Math.Round(speed)+" px/s. Revoir la distance ou le temps de relance.",6);
                if(speed>50){speeds.Add(speed);if(speeds.Count>12)speeds.RemoveAt(0);}
            }else speeds.Clear();
            stack=p.IsCircle&&o.IsCircle&&d<r*.27&&dt<=p.BeatLength ? stack+1:0;
            if(stack==3)res.Flag(t,"pile","Quatre appuis quasi superposes. Confirmer le stack ou ouvrir la trajectoire.",0);
            for(int j=i-2;j>=0 && j>=i-40 && t-a[j].Time<pre;j--){
                var q=a[j];if(q.IsSpinner)continue;
                double sep=(o.Pos-q.Pos).Len;
                if(sep<.62*r && sep>.20*r && (t-q.Time)>.55*q.BeatLength){
                    res.Flag(t,"lecture","Retour pres de "+Math.Round(q.Time)+" ms. Decaler le retour ou expliciter le stack.",3);
                    break;
                }
            }
            if(i<2)continue;
            var b=a[i-2];double prev=p.Time-b.Time;
            bool circle=b.IsCircle&&p.IsCircle&&o.IsCircle;
            bool regular=circle && Math.Abs(prev-dt)<=3 && dt<=p.BeatLength*1.02;
            same=regular?same+1:0;
            if(same==30 && dt>p.BeatLength*.30)
                res.Flag(t,"pulsation uniforme","32 cercles reguliers. Comparer les accents et silences sur deux phrases.",0);
            Vec u=p.Pos-b.Pos,v=o.Pos-p.Pos;
            flat=regular && u.Len>r*.38 && Math.Abs(u.Len-v.Len)<.12*u.Len && Vec.Dot(u.Norm(),v.Norm())>.975 ?flat+1:0;
            if(flat==6 && (o.Pos-a[i-7].Pos).Len>6.4*u.Len)res.Flag(t,"ligne reguliere","Huit cercles presque rectilignes. Confirmer le trait ou travailler sa resolution.",0);
            if(circle && dt<.31*p.BeatLength && prev<.31*b.BeatLength && Math.Min(u.Len,v.Len)>r*1.1 &&
                Vec.Dot(u.Norm(),v.Norm())<-.90 && (o.Pos-b.Pos).Len<r*.85)
                res.Flag(t,"retour rapide","Demi-tour tres ferme au milieu du run. Tester le cut et le retour.",3);
            if(i>=23 && i%4==3){
                int k=i-23;
                bool repeat=true;
                for(int l=k+4;l<=i;l++){
                    var x=a[l];var y=a[l-4];
                    if(!x.IsCircle||!y.IsCircle||(x.Pos-y.Pos).Len>r*.42 ||
                       (l>k+4 && Math.Abs((x.Time-a[l-1].Time)-(y.Time-a[l-5].Time))>4)){repeat=false;break;}
                }
                if(repeat)res.Flag(t,"boucle fixe","Six cycles proches de quatre notes. Conserver si exercice, sinon varier la reponse.",0);
            }
        }
        res.Lines=res.Lines.OrderBy(x=>x.StartsWith("ERREUR")?0:
            x.Contains("sortie slider")||x.Contains("pic local")?1:x.Contains("lecture")?2:3).ToList();
        return res;
    }
    public string Summary(){
        return "V5 ["+(Errors>0?"CORRIGER":Warnings>0?"A REVOIR":"A TESTER")+"] "+Errors+" erreur(s), "+Warnings+" alerte(s) avant regroupement.\r\n"+
            string.Join("\r\n",Lines.Take(24).ToArray())+(Lines.Count>24?"\r\nRapport console limite a 24 extraits.":"");
    }
    public static string FileReport(string path){
        var r=Check(OsuParser.Parse(path));return r.Summary()+"\r\n"+string.Join("\r\n",r.Lines.Skip(24).ToArray());
    }
    public static bool SameRhythm(Beatmap a,Beatmap b){
        if(a.Objects.Count!=b.Objects.Count)return false;
        for(int i=0;i<a.Objects.Count;i++){
            var x=a.Objects[i];var y=b.Objects[i];
            if(x.Time!=y.Time||Math.Abs(x.EndTime-y.EndTime)>2||(x.Type&11)!=(y.Type&11)||x.Slides!=y.Slides)return false;
        }
        return true;
    }
 }
}
