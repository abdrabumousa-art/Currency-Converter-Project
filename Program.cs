using System;
using System.IO;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
namespace Exchange
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while(true)
            {
                using(var login=new Login())
                    if(login.ShowDialog()!=DialogResult.OK) return;
                var archive=new Archive(Path.Combine(Application.StartupPath,"Data"));
                try
                {
                    var errors=archive.Load(Directory.GetFiles(archive.Folder,"*.json"),false);
                    if(errors.Count>0) MessageBox.Show(string.Join(Environment.NewLine,errors));
                }
                catch(Exception) { MessageBox.Show("تعذر فتح مجلد البيانات. استورد الملفات من شاشة الأسعار."); }
                using(var shell=new Shell(archive))
                {
                    Application.Run(shell);
                    if(!shell.Logout) return;
                }
            }
        }
    }
}
