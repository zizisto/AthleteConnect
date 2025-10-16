using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.CQRS.Queries
{
    public record FilterModel(string FieldName, string Comparision, string FieldValue);
}
