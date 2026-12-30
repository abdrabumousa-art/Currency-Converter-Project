using System;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Exchange
{
    sealed class Prices : ScreenPage
    {
        internal ComboBox dates;
        internal DataGridView table;
        Label info;
        readonly Dictionary<string,string> names=new Dictionary<string,string> {
            {"USD","الدولار الأمريكي"},{"ILS","الشيكل"},{"JOD","الدينار الأردني"},{"EGP","الجنيه المصري"},
            {"SAR","الريال السعودي"},{"AED","الدرهم الإماراتي"},{"KWD","الدينار الكويتي"},
            {"QAR","الريال القطري"},{"BHD","الدينار البحريني"},{"OMR","الريال العماني"},{"TRY","الليرة التركية"} };
        public Prices(Shell app):base(app,"أسعار العملات")
        {
            dates=C(602,104,200);
            B("استيراد JSON",22,96,180,44,Import,true);
            info=L("",222,96,350,44,10,true);
            table=Grid(22,158,780,388,"الرمز","العملة","لكل دولار");
            dates.FormattingEnabled=true;
            dates.Format+=(s,e)=>e.Value=((Day)e.ListItem).Date.ToString("dd-MM-yyyy");
            dates.SelectedIndexChanged+=(s,e)=>RefreshDay();
            foreach(var d in Book.All.Reverse()) dates.Items.Add(d);
            if(dates.Items.Count>0) dates.SelectedIndex=0;
            else info.Text="لا توجد أسعار، استورد ملفاً صالحاً";
        }
        internal void RefreshDay()
        {
            var day=dates.SelectedItem as Day;
            table.Rows.Clear();
            if(day==null) return;
            var codes=day.Codes.ToList();
            foreach(var k in codes) table.Rows.Add(k,names.ContainsKey(k)?names[k]:k,F(day[k]));
            info.Text=day.Date.ToString("dd-MM-yyyy")+"    •    عدد العملات  "+codes.Count;
        }
        void Import()
        {
            using(var dialog=new OpenFileDialog {Multiselect=true,Filter="JSON (*.json)|*.json"})
            {
                if(dialog.ShowDialog()!=DialogResult.OK) return;
                var errors=Book.Load(dialog.FileNames,true);
                MessageBox.Show("الملفات المقبولة  "+(dialog.FileNames.Length-errors.Count)+Environment.NewLine+string.Join(Environment.NewLine,errors));
                App.Open(1);
            }
        }
    }

    sealed class Pairs : ScreenPage
    {
        internal DataGridView table;
        Label info;
        public Pairs(Shell app):base(app,"الأزواج المفضلة")
        {
            table=Grid(22,105,780,342,"من عملة","إلى عملة");
            B("استخدام الزوج",592,483,210,46,Use,true);
            B("حذف المحدد",22,483,184,46,Delete);
            info=L("",214,483,370,46,10);
            table.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0 && e.ColumnIndex>=0) { table.CurrentCell=table[0,e.RowIndex]; Use(); }};
            Reload();
        }
        void Reload()
        {
            table.Rows.Clear();
            foreach(var p in App.Saved.Rows) table.Rows.Add(p.Item1,p.Item2);
            info.Text=table.Rows.Count==0?"المفضلة فارغة":"تُمسح الأزواج عند تسجيل الخروج";
        }
        internal void Delete()
        {
            if(table.CurrentRow==null) {info.Text="اختر زوجاً أولاً";return;}
            App.Saved.Remove(table.CurrentRow.Index); Reload();
        }
        internal void Use()
        {
            if(table.CurrentRow==null) {info.Text="اختر زوجاً أولاً";return;}
            var pair=App.Saved.Rows[table.CurrentRow.Index];
            if(Book.Latest==null || !Book.Latest.Has(pair.Item1) || !Book.Latest.Has(pair.Item2))
            {info.Text="الزوج غير متاح في أحدث ملف";return;}
            App.Open(2,pair.Item1,pair.Item2);
        }
    }
}
