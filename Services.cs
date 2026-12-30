using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace Exchange
{
    public sealed class Day
    {
        public DateTime Date { get; private set; }
        private readonly Dictionary<string,decimal> rates = new Dictionary<string,decimal>();
        public IEnumerable<string> Codes { get { return rates.Keys.OrderBy(x=>x); } }
        public decimal this[string code] { get { return rates[code]; } }
        public bool Has(string code) { return rates.ContainsKey(code); }

        public Day(string json)
        {
            var obj = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string,object>;
            DateTime date;
            if(obj==null || !obj.ContainsKey("date") ||
               !DateTime.TryParseExact(obj["date"] as string,"yyyy-MM-dd", CultureInfo.InvariantCulture,DateTimeStyles.None,out date)
               || date.Year<1753 || date.Year>9998)
                throw new FormatException("التاريخ غير صالح");
            Date=date;
            if(!obj.ContainsKey("base") || (obj["base"] as string)!="USD")
                throw new FormatException("العملة المرجعية يجب أن تكون USD");
            var map=obj.ContainsKey("rates") ? obj["rates"] as Dictionary<string,object> : null;
            if(map==null) throw new FormatException("قاموس الأسعار مفقود");
            foreach(var entry in map)
            {
                object v=entry.Value;
                if(!Regex.IsMatch(entry.Key,@"\A[A-Z]{3}\z") ||
                   !(v is int || v is long || v is decimal || v is double))
                    throw new FormatException("رمز أو قيمة غير صالحة");
                decimal price=Convert.ToDecimal(v,CultureInfo.InvariantCulture);
                if(price<=0) throw new FormatException("يشترط أن يكون السعر موجباً");
                rates.Add(entry.Key,price);
            }
            if(!Has("USD") || rates["USD"]!=1m) throw new FormatException("يجب أن يساوي الدولار واحداً");
        }
    }

    public interface IExchange
    {
        decimal ConvertAmount(decimal amount,string from,string to);
    }

    public sealed class Archive : IExchange
    {
        private readonly SortedList<DateTime,Day> days=new SortedList<DateTime,Day>();
        public IEnumerable<Day> All { get { return days.Values.Select(x=>x); } }
        public Day Latest { get { return days.Count==0 ? null : days.Values[days.Count-1]; } }
        public readonly string Folder;
        public Archive(string folder) { Folder=folder; }

        // Validate before replacing the existing day. Keep each input independent.
        public List<string> Load(IEnumerable<string> files,bool persist)
        {
            var errors=new List<string>();
            foreach(string path in files)
            {
                try
                {
                    string json=File.ReadAllText(path);
                    var d=new Day(json);
                    if(persist)
                    {
                        Directory.CreateDirectory(Folder);
                        string file=Path.Combine(Folder,d.Date.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)+".json");
                        string tmp=file+".tmp";
                        File.WriteAllText(tmp,json);
                        if(File.Exists(file)) File.Replace(tmp,file,null);
                        else File.Move(tmp,file);
                    }
                    days[d.Date]=d;
                }
                catch(Exception ex)
                {
                    errors.Add(Path.GetFileName(path)+" — "+(ex is FormatException ? ex.Message : "تعذرت قراءة البيانات أو حفظها"));
                }
            }
            return errors;
        }
        public decimal ConvertAmount(decimal amount,string from,string to)
        {
            if(amount<0 || Latest==null || !Latest.Has(from) || !Latest.Has(to))
                throw new ArgumentException("راجع المبلغ والعملتين");
            return amount*(Latest[to]/Latest[from]);
        }
        public List<Day> Series(string code,DateTime start,DateTime end)
        {
            if(start.Date>end.Date || code=="USD") throw new ArgumentException("راجع الفترة والعملة");
            return All.Where(d=>d.Date>=start.Date && d.Date<=end.Date && d.Has(code)).ToList();
        }
    }

    public sealed class Favorites
    {
        private readonly List<Tuple<string,string>> pairs=new List<Tuple<string,string>>();
        public List<Tuple<string,string>> Rows { get { return pairs.ToList(); } }
        public bool Add(string a,string b)
        {
            var pair=Tuple.Create(a,b);
            if(pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }
        public void Remove(int index) { pairs.RemoveAt(index); }
        public void Clear() { pairs.Clear(); }
    }
}
