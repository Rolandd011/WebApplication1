using System;
using System.Collections.Generic;

namespace WebApplication1.Models.DbMysqlModels;

public partial class Naplo
{
    public int Id { get; set; }

    public DateOnly Datum { get; set; }

    public TimeOnly Ido { get; set; }

    public int Telepid { get; set; }

    public double Magnitudo { get; set; }

    public double Intenzitas { get; set; }
}
