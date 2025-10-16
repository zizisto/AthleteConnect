using AthleteConnect.Domain.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Interfaces.Contacts
{

    public interface IContactService
    {
        ContactInfo GetContactInfo();
    }

}
