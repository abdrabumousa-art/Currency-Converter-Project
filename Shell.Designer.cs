using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace Exchange
{
    public sealed class Login : Surface
    {
        internal TextBox user,password;
        internal Label status;
        public Login()
        {
            ClientSize=new Size(600,390); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
            int x=255;
            var block=Put(new Panel {BackColor=Style.Rail,ForeColor=Color.White},x>100?0:388,0,212,390);
            L(Style.Brand,4,108,204,70,25,true,block);
            L("نظام تحويل العملات",4,178,204,50,12,false,block);
            L("دخول المستخدم",x,26,300,44,18,true);
            L("اسم المستخدم",x,82,300,30);
            user=T(x,116,300);
            L("كلمة المرور",x,160,300,30);
            password=T(x,194,300); password.PasswordChar='●';
            status=L("",x,234,300,36,10);
            AcceptButton=B("تسجيل الدخول",x,282,300,48,Submit,true);
            ActiveControl=user;
        }
        internal void Submit()
        {
            if(user.Text=="Admin" && password.Text=="123") DialogResult=DialogResult.OK;
            else { password.Clear(); password.Focus(); status.Text="اسم المستخدم أو كلمة المرور غير صحيحة"; }
        }
    }

    public sealed class Shell : Surface
    {
        internal readonly Favorites Saved=new Favorites();
        internal readonly Archive Book;
        internal bool Logout;
        internal ScreenPage Current;
        readonly Panel host=new Panel {AutoScroll=true};
        readonly Panel rail=new Panel {BackColor=Style.Rail,ForeColor=Color.White};
        readonly Button[] links=new Button[6];
        readonly string[] names={"الرئيسية","أسعار العملات","تحويل العملات","المفضلة","التحليل التاريخي","تسجيل الخروج"};
        readonly string[] shortNames={"بيت","أسعار","حوّل","أزواج","رسم","خروج"};
        readonly Label brand;
        int selected;
        public Shell(Archive archive)
        {
            Book=archive; ClientSize=new Size(1050,620); MinimumSize=new Size(780,500);
            rail.Width=200; rail.Dock=DockStyle.Right; host.Dock=DockStyle.Fill;
            Controls.Add(host); Controls.Add(rail);
            brand=L(Style.Brand,0,12,200,55,21,true,rail);
            B("☰",8,75,54,36,Fold,false,rail).AccessibleName="طي أو توسيع القائمة";
            for(int i=0;i<6;i++)
            {
                int index=i;
                links[i]=B(names[i],0,125+i*52,200,46,()=>Open(index),false,rail);
                links[i].ForeColor=Color.White;
            }
            FormClosed+=(s,e)=>Saved.Clear();
            Open(0);
        }
        internal void Fold()
        {
            bool narrow=rail.Width>100;
            rail.Width=narrow?74:200; brand.Width=rail.Width;
            brand.Text=narrow?Style.Brand.Substring(0,1):Style.Brand;
            for(int i=0;i<6;i++) { links[i].Width=rail.Width; links[i].Text=narrow?shortNames[i]:names[i]; }
        }
        internal void Open(int index,string from=null,string to=null)
        {
            if(index==5) { Logout=true; Saved.Clear(); Close(); return; }
            selected=index;
            for(int i=0;i<6;i++) links[i].BackColor=i==selected?Style.Accent:Style.Rail;
            if(Current!=null) {host.Controls.Remove(Current); Current.Dispose();}
            switch(index)
            {
                case 1: Current=new Prices(this); break;
                case 2: Current=new ConvertPage(this,from,to); break;
                case 3: Current=new Pairs(this); break;
                case 4: Current=new History(this); break;
                default: Current=new Home(this); break;
            }
            host.AutoScrollPosition=Point.Empty;
            host.Controls.Add(Current);
            Current.Show();
        }
    }

    public abstract class ScreenPage : Surface
    {
        protected readonly Shell App;
        protected Archive Book {get {return App.Book;}}
        protected ScreenPage(Shell app,string title)
        {
            App=app; TopLevel=false; FormBorderStyle=FormBorderStyle.None;
            ClientSize=new Size(826,578); StartPosition=FormStartPosition.Manual;
            L(title,420,12,382,54,19,true).TextAlign=ContentAlignment.MiddleLeft;
            L(Style.Brand+"   /   "+(Book.Latest==null?"لا توجد أسعار":Book.Latest.Date.ToString("dd-MM-yyyy")),22,22,300,36,11,true).BackColor=Style.Tint;
            Put(new Panel {BackColor=Style.Accent},22,73,780,3);
        }
        protected static string F(decimal n) {return n.ToString("0.0000");}
    }

    sealed class Home : ScreenPage
    {
        public Home(Shell a):base(a,"أهلاً بك، Admin")
        {
            L("اختر المهمة التي تريد تنفيذها",22,95,780,54,15,true);
            string[] items={"استعراض الأسعار واستيراد الملفات","تحويل مبلغ بأحدث سعر","استخدام الأزواج المحفوظة","مقارنة الأسعار عبر الأيام"};
            int[] order={2,1,4,3};
            for(int i=0;i<4;i++)
            {
                int n=order[i];
                B(items[n-1],22+(1-i%2)*398,172+i/2*144,382,126,()=>App.Open(n),i==0);
            }
            L(Book.Latest==null?"استورد ملفات الأسعار للبدء": "عملات اليوم الأخير   "+Book.Latest.Codes.Count()+"     •     أيام الأرشيف   "+Book.All.Count()+"     •     المفضلة   "+App.Saved.Rows.Count,22,480,780,60,12,true).BackColor=Style.Card;
        }
    }
}
