using System;
using System.Drawing;
using System.Windows.Forms;

namespace Exchange
{
    internal static class Style
    {
        public static readonly Color Ink=Hex("113C38"), Paper=Hex("EEF6F3"), Card=Hex("FFFFFF"), Accent=Hex("087564"), Tint=Hex("D5EBE4"), Rail=Hex("103E39");
        public const string Brand="عبد الرحمن";
        public static readonly int Variant=1;
        static Color Hex(string h) { return ColorTranslator.FromHtml("#"+h); }
    }
    public class Surface : Form
    {
        protected Surface()
        {
            AutoScaleMode=AutoScaleMode.None;
            Font=new Font("Tahoma",10);
            BackColor=Style.Paper; ForeColor=Style.Ink;
            RightToLeft=RightToLeft.Yes;
            StartPosition=FormStartPosition.CenterScreen;
            Text=Style.Brand+"   |   تحويل العملات";
            DoubleBuffered=true;
        }
        protected T Put<T>(T item,int x,int y,int w,int h,Control parent=null) where T:Control
        {
            item.SetBounds(x,y,w,h);
            (parent??this).Controls.Add(item);
            return item;
        }
        protected Label L(string text,int x,int y,int w,int h,int size=11,bool strong=false,Control p=null)
        {
            return Put(new Label {Text=text,TextAlign=ContentAlignment.MiddleCenter,
                Font=new Font("Tahoma",size,strong?FontStyle.Bold:FontStyle.Regular),
                BackColor=Color.Transparent,AutoEllipsis=true},x,y,w,h,p);
        }
        protected Button B(string text,int x,int y,int w,int h,Action click,bool primary=false,Control p=null)
        {
            var b=Put(new Button {Text=text,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,
                UseVisualStyleBackColor=false,BackColor=primary?Style.Accent:Style.Tint,
                ForeColor=primary?Color.White:Style.Ink},x,y,w,h,p);
            b.FlatAppearance.BorderSize=0;
            b.Click+=(s,e)=>click();
            return b;
        }
        protected TextBox T(int x,int y,int w)
        {
            return Put(new TextBox {Font=new Font("Tahoma",15),TextAlign=HorizontalAlignment.Center,
                BackColor=Style.Card,ForeColor=Style.Ink,RightToLeft=RightToLeft.No,BorderStyle=BorderStyle.FixedSingle},x,y,w,36);
        }
        protected ComboBox C(int x,int y,int w)
        {
            return Put(new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,
                Font=new Font("Tahoma",12),BackColor=Style.Card,ForeColor=Style.Ink,FlatStyle=FlatStyle.Flat},x,y,w,34);
        }
        protected DataGridView Grid(int x,int y,int w,int h,params string[] titles)
        {
            var table=Put(new DataGridView { ReadOnly=true,AutoGenerateColumns=false,
                AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,
                RowHeadersVisible=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,EnableHeadersVisualStyles=false,
                BackgroundColor=Style.Card,BorderStyle=BorderStyle.None,CellBorderStyle=DataGridViewCellBorderStyle.None,
                ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None,ColumnHeadersHeight=34},x,y,w,h);
            table.RowTemplate.Height=29;
            table.DefaultCellStyle=new DataGridViewCellStyle {Font=this.Font,BackColor=Style.Card,ForeColor=Style.Ink,
                SelectionBackColor=Style.Accent,SelectionForeColor=Color.White,Alignment=DataGridViewContentAlignment.MiddleCenter};
            table.AlternatingRowsDefaultCellStyle.BackColor=Style.Tint;
            table.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle {Font=this.Font, BackColor=Style.Rail,ForeColor=Color.White,
                Alignment=DataGridViewContentAlignment.MiddleCenter,SelectionBackColor=Style.Rail };
            foreach(var title in titles) table.Columns.Add(new DataGridViewTextBoxColumn {HeaderText=title,SortMode=DataGridViewColumnSortMode.NotSortable});
            return table;
        }
    }
}
