using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Exchange;
class Checks
{
    static int n;
    static void Check(bool ok,string name) {if(!ok)throw new Exception(name);n++;}
    static void Snap(Form form,string name)
    {
        Application.DoEvents(); form.Refresh(); Application.DoEvents();
        if(!Directory.Exists("shots"))return;
        using(var bmp=new Bitmap(form.ClientSize.Width,form.ClientSize.Height))
        using(var g=Graphics.FromImage(bmp))
        {
            g.CopyFromScreen(form.PointToScreen(Point.Empty),Point.Empty,bmp.Size);
            bmp.Save("shots/"+Style.Variant+name+".png");
        }
    }
    [STAThread] static void Main()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        Application.EnableVisualStyles();
        string tmp=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
        var a=new Archive(tmp);
        string[] files=Directory.GetFiles("Data","*.json").OrderByDescending(x=>x).ToArray();
        Check(a.Load(files,true).Count==0,"load");
        Check(a.All.Count()==5 && a.All.All(x=>x.Codes.Count()==11),"11");
        Check(a.Latest.Date==new DateTime(2026,12,5),"latest");
        Check(a.ConvertAmount(100,"USD","ILS")==328.39m,"100");
        Check(a.ConvertAmount(10,"ILS","ILS")==10,"identity");
        Check(a.ConvertAmount(0,"USD","ILS")==0,"zero");
        Check(a.ConvertAmount(20,"JOD","EGP")==20*(53.78m/0.709m),"cross");
        var json=File.ReadAllText(files[0]);
        foreach(var bad in new[]{"bad",json.Replace("12-05","13-31"),json.Replace("1.0,","2.0,"),json.Replace("3.2839","-2"),json.Replace("USD","XXX")})
        {
            string test=Path.Combine(tmp,"bad.txt");File.WriteAllText(test,bad);
            Check(a.Load(new[]{test},true).Count==1 && a.Latest["ILS"]==3.2839m,"invalid");
        }
        var gap=new Archive(tmp);
        gap.Load(new[]{files.First(),files.Last()},false);
        Check(gap.Series("ILS",a.All.First().Date,a.Latest.Date).Count==2,"gap");
        using(var l=new Login())
        {
            l.Show(); l.user.Text="Admin";l.password.Text="bad";l.Submit();
            Check(l.password.Text=="" && l.DialogResult!=DialogResult.OK,"login deny");
            l.password.Text="123";l.Submit();Check(l.DialogResult==DialogResult.OK,"login allow");
        }
        using(var shell=new Shell(a))
        {
            shell.Show(); Snap(shell,"home");shell.Fold();shell.Fold();
            shell.Open(1);var p=(Prices)shell.Current;
            Check(p.table.ColumnCount==3 && p.table.Rows.Count==11 && p.table.ReadOnly,"grid");
            p.dates.SelectedIndex=4;
            Check(p.table.Rows.Cast<DataGridViewRow>().Any(r=>r.Cells[2].Value.ToString()=="3.2482"),"first");
            Snap(shell,"prices");
            shell.Open(2);var c=(ConvertPage)shell.Current;c.amount.Text="100";
            Check(c.result.Text=="328.39" && c.result.ReadOnly,"conversion");
            Snap(shell,"convert");
            c.Swap();Check(c.source.Text=="ILS" && c.target.Text=="USD","swap");c.Swap();
            c.amount.Text="-5";Check(c.result.Text=="","negative");c.amount.Text="abc";Check(c.result.Text=="","letters");
            c.amount.Text="٠"; Check(c.result.Text=="0.00","arabic");
            c.Save();c.Save();Check(shell.Saved.Rows.Count==1,"dedupe");
            shell.Open(3);var pairs=(Pairs)shell.Current;
            Check(pairs.table.ColumnCount==2 && pairs.table.Rows.Count==1,"pairs");
            pairs.Use(); c=(ConvertPage)shell.Current;Check(c.source.Text=="USD" && c.target.Text=="ILS","reuse");
            shell.Open(3);((Pairs)shell.Current).Delete();Check(shell.Saved.Rows.Count==0,"delete");
            shell.Open(4);var h=(History)shell.Current;
            Check(!h.currency.Items.Contains("USD") && h.points.Count==5 && h.stats.Text.Contains("3.2904") && h.stats.Text.Contains("3.2693"),"history "+h.stats.Text);
            Snap(shell,"chart");
            h.start.Value=a.Latest.Date.AddDays(1);Check(h.points.Count==0,"reverse");
            h.end.Value=h.start.Value;Check(h.points.Count==0,"empty");
            shell.Saved.Add("USD","ILS");shell.Open(5);Check(shell.Saved.Rows.Count==0 && shell.Logout,"logout");
        }
        Directory.Delete(tmp,true);
        Console.WriteLine(Style.Brand+" PASS "+n);
    }
}
