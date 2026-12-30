using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Exchange
{
    sealed class History : ScreenPage
    {
        internal DateTimePicker start,end;
        internal ComboBox currency;
        internal Label stats;
        internal List<Day> points=new List<Day>();
        readonly Panel plot;
        string code;
        public History(Shell app):base(app,"التحليل التاريخي")
        {
            L("من تاريخ",614,86,188,32); L("إلى تاريخ",410,86,188,32); L("العملة",227,86,160,32);
            start=Picker(614); end=Picker(410); currency=C(227,120,160);
            B("عرض الرسم",22,110,178,44,DrawSeries,true);
            plot=Put(new Panel {BackColor=Style.Card},22,174,780,305);
            stats=L("",22,496,780,52,11,true); stats.BackColor=Style.Tint;
            plot.Paint+=PaintChart;
            foreach(string c in Book.All.SelectMany(d=>d.Codes).Distinct().OrderBy(c=>c))
                if(c!="USD") currency.Items.Add(c);
            if(Book.Latest!=null)
            {
                start.Value=Book.All.First().Date; end.Value=Book.Latest.Date;
                if(currency.Items.Count>0) currency.SelectedIndex=currency.Items.Contains("ILS")?currency.Items.IndexOf("ILS"):0;
            }
            start.ValueChanged+=(s,e)=>DrawSeries();end.ValueChanged+=(s,e)=>DrawSeries();
            currency.SelectedIndexChanged+=(s,e)=>DrawSeries();
            DrawSeries();
        }
        DateTimePicker Picker(int x)
        {
            return Put(new DateTimePicker {Format=DateTimePickerFormat.Custom,CustomFormat="dd-MM-yyyy",Font=new Font("Tahoma",11)},x,120,188,32);
        }
        internal void DrawSeries()
        {
            points.Clear(); plot.Invalidate();
            if(start.Value.Date>end.Value.Date) {stats.Text="تاريخ البداية بعد تاريخ النهاية";return;}
            if(currency.SelectedIndex<0) {stats.Text="لا توجد عملة للتحليل";return;}
            code=currency.Text;
            points=Book.Series(code,start.Value,end.Value);
            if(points.Count==0) {stats.Text="لا توجد بيانات في هذه الفترة";return;}
            var values=points.Select(d=>d[code]).ToList();
            decimal mean=values.Sum(x=>x/values.Count);
            stats.Text="الأيام  "+values.Count+"      |      الأدنى  "+F(values.Min())+"      |      الأعلى  "+F(values.Max())+"      |      المتوسط  "+F(mean);
        }
        void PaintChart(object sender,PaintEventArgs e)
        {
            if(points.Count==0) return;
            var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            decimal low=points.Min(d=>d[code]),high=points.Max(d=>d[code]);
            int span=(points.Last().Date-points.First().Date).Days;
            using(var ink=new SolidBrush(Style.Ink))
            using(var brush=new SolidBrush(Style.Accent))
            using(var pen=new Pen(Style.Accent,3))
            using(var faint=new Pen(Style.Tint,2))
            using(var fmt=new StringFormat {Alignment=StringAlignment.Center})
            {
                g.DrawString("وحدات "+code+" لكل دولار",Font,ink,390,9,fmt);
                for(int j=0;j<=4;j++)
                {
                    float y=48+46*j;
                    g.DrawLine(faint,96,y,728,y);
                    if(low!=high || j==2) g.DrawString(F(high-(high-low)/4*j),Font,ink,46,y-9,fmt);
                }
                var path=new List<PointF>();
                float last=-100;
                foreach(var d in points)
                {
                    float x=span==0?412:96+632f*(d.Date-points.First().Date).Days/span;
                    float y=low==high?140:232-184*(float)((d[code]-low)/(high-low));
                    path.Add(new PointF(x,y));
                    if(x-last>103 && (x<=622 || x==728))
                    {g.DrawString(d.Date.ToString("dd-MM-yyyy"),Font,ink,x,245,fmt);last=x;}
                }
                if(path.Count>1) g.DrawLines(pen,path.ToArray());
                foreach(var pt in path) g.FillEllipse(brush,pt.X-5,pt.Y-5,10,10);
                g.DrawString("التاريخ",Font,ink,390,275,fmt);
            }
        }
    }
}
