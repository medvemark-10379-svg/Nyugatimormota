using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projektfeladat.interfaces;
using SQLite;

namespace Projektfeladat.mvvm.model
{
    [System.ComponentModel.DataAnnotations.Schema.Table("Menhely")]
    public class Menhely: TableData
    {
        public string hely {  get; set; }
        public string Kep { get; set; }
        [NotNull]
        public string Nev { get; set; }
        [NotNull]
        public string Leiras { get; set; }

    }
}
