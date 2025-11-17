using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BadCalc_VeryBad
{
    public class EntityDataTxt
    {
        private readonly ArrayList global = new ArrayList();
        public void SaveLastUse()
        {
            string contenido = string.Join(",", global.ToArray());
            File.WriteAllText("leftover.tmp", contenido);
        }
        public void SaveHistoryLine(string valueA, string valueB, string operation, double res)
        {
            string line = valueA + "|" + valueB + "|" + operation + "|" + res.ToString("0.###############", CultureInfo.InvariantCulture);
            AddNewLineHistory(line);
            global.Add(line);
        }
        public void ShowHistory()
        {
            foreach (var item in global)
            {
                Console.WriteLine(item);
            }
        }
        public static void AddNewLineHistory(string line)
        {
            File.AppendAllText("history.txt", line + Environment.NewLine);
        }

    }
}
