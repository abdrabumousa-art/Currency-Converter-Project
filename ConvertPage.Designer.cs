using System;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
namespace Exchange
{
    sealed class ConvertPage : ScreenPage
    {
        internal ComboBox source,target;
        internal TextBox amount,result;
        internal Label rate,notice;
        readonly IExchange calculator;

        public ConvertPage(Shell app,string from,string to):base(app,"تحويل العملات")
        {
            calculator=Book;
            L("من عملة",522,95,280,32,11,true);
            source=C(522,135,280);
            L("إلى عملة",22,95,280,32,11,true);
            target=C(22,135,280);
            L("المبلغ",522,242,280,32,11,true);
            amount=T(522,282,280);
            L("الناتج",22,242,280,32,11,true);
            result=T(22,282,280);
            B("تبديل العملات",338,126,145,38,Swap);
            result.ReadOnly=true;
            result.TabStop=false;
            amount.TabIndex=0; source.TabIndex=1; target.TabIndex=2;
            rate=L("",22,382,780,44,13,true);
            rate.BackColor=Style.Tint;
            rate.RightToLeft=RightToLeft.No;
            notice=L("",22,510,780,52,11,true);
            AcceptButton=B("تحويل",610,450,192,44,Calculate,true);
            B("إضافة للمفضلة",22,450,184,44,Save);
            int offset=222;
            foreach(string preset in new[]{"10","50","100"}) {
                string value=preset;
                B(value,offset,450,118,44,()=>amount.Text=value); offset+=125;
            }
            if(Book.Latest==null) {notice.Text="استورد ملف أسعار من صفحة الأسعار";return;}
            foreach(var code in Book.Latest.Codes) {source.Items.Add(code);target.Items.Add(code);}
            source.SelectedItem=from??"USD";
            target.SelectedItem=to??(Book.Latest.Has("ILS")?"ILS":"USD");
            amount.Text="1";
            amount.TextChanged+=(s,e)=>Calculate();
            source.SelectedIndexChanged+=(s,e)=>Calculate();
            target.SelectedIndexChanged+=(s,e)=>Calculate();
            Calculate();
        }
        internal void Swap()
        {
            int first=source.SelectedIndex;
            source.SelectedIndex=target.SelectedIndex;
            target.SelectedIndex=first;
            Calculate();
        }
        internal void Save()
        {
            if(source.SelectedIndex<0 || target.SelectedIndex<0) {notice.Text="اختر عملتين";return;}
            notice.Text=App.Saved.Add(source.Text,target.Text)?"تم حفظ الزوج لهذه الجلسة":"الزوج موجود في المفضلة";
        }
        internal void Calculate()
        {
            result.Clear(); notice.Text=""; rate.Text="";
            if(source.SelectedIndex<0 || target.SelectedIndex<0) {notice.Text="لا توجد أسعار متاحة";return;}
            try
            {
                rate.Text="1 "+source.Text+"  =  "+calculator.ConvertAmount(1,source.Text,target.Text).ToString("0.0000####")+" "+target.Text;
                decimal n;
                string raw=amount.Text.Trim().Replace('٫','.');
                for(int i=0;i<10;i++) raw=raw.Replace("٠١٢٣٤٥٦٧٨٩"[i],(char)('0'+i));
                if(!decimal.TryParse(raw,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out n) || n<0)
                {notice.Text="أدخل مبلغاً غير سالب، مثل 25.50";return;}
                result.Text=calculator.ConvertAmount(n,source.Text,target.Text).ToString("0.00######");
            }
            catch(OverflowException) {notice.Text="القيمة كبيرة جداً، جرّب مبلغاً أصغر";}
        }
    }
}
