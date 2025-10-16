using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AthleteConnect.Domain.Enums;


[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AuditType
{
    None = 0,
    Create = 1,
    Update = 2,
    Delete = 3
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Roles
{
    Student = 1,
    Athlete = 2,
    [Display(Name = "Student athlete")]
    StudentAthlete = 3,
    Recruiter = 4,
    School = 5,
    Club = 6,
    Admin = 7,
    Manager = 8
}

