using SNL;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Shapes;

namespace CSV2Class
{
    // ///////////////////////////////////////////////////////////////////
   public class Ccsv
    {
        private string _path;
        private string[] _headers;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public Ccsv()
        {
           _path = string.Empty;
        }
        //================================================================
        public string Path => _path;
        public string[] Headers => _headers;
        //================================================================
        public bool WriteClass(string path)
        {
            bool b = false; StreamWriter sw = null;
            try
            {
                sw = new StreamWriter(path, false, Encoding.UTF8);
                sw.WriteLine("/t/tpublic Class <xxx>");
                sw.WriteLine("/t/t{");
                for (int ix=0;ix<_headers.Length;ix++)
                {
                    sw.WriteLine("        " + _headers[ix]);
                }
                sw.WriteLine("    }");
                sw.WriteLine("}");
                sw.Close();
                b = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error writing class file:/n" + ex.Message);
                b = false;
            }
            finally
            {
                if (sw != null) sw.Dispose();
            }
            return b;
        }
        //................................................................
        public static Ccsv Readcav(string path)
        {
            //POS Orders,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
            //, ID, Number, Subtotal, Total (Line) Discounts,Member Discount,
            //Manual Discount,Order - level Discount,Tax,Tip,Auto - gratuity,
            //Gift cards, Prepaid minimums,Total,Processing fees charged by Silver Gate Yacht Club,
            //Surcharge charged by Silver Gate Yacht Club, Payment processing,Customer,Line items,
            //Payment Method,Status,Created At, Confirmed, Order ID,Location,Table,Server,Event Name,
            //Email, Customer ID,Requires shipping, Customer Street,Customer Apt/ Suite,Customer City,
            //Customer State,Customer Zip, Customer Country,Member Number, Reciprocal Member,
            //Reciprocal Member Number,Reciprocal Club, Covers, Notes

            string st,sn; FileStream fs = null; StreamReader sr = null; Ccsv csv = null;
            try
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                sr = new StreamReader(fs);
                csv = new Ccsv();
                while ((st = sr.ReadLine()) != null)
                {
                    string[] sa = CSNUtil.CSVSplit(st, ',');
                    if(sa.Length==0)continue;
                    if (sa[1].Length==0) continue;
                    csv._headers = new string[sa.Length];
                    for (int ix=0;ix<sa.Length;ix++)
                    {
                        string s = sa[ix].ToLower().Trim();
                        if (s.Length == 0) s = "empty";
                        sn="private string  _"+s+" = string.empty;";
                        csv._headers[ix] = sn;
                    }
                    break;
                }
                sr.Close();
                fs.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading CSV file:/n" + ex.Message);
                csv = null;

            }
            finally
            {
                if (sr != null) sr.Dispose();
                if (fs != null) fs.Dispose();
            }
            return csv;

        }

    }
}
