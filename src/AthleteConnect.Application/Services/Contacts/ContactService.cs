using AthleteConnect.Application.Interfaces.Contacts;
using AthleteConnect.Domain.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Services.Contacts
{
    public class ContactService : IContactService
    {
        public ContactInfo GetContactInfo()
        {
            return new ContactInfo
            {
                CompanyName = "AthleteConnect Inc.",
                Address = "123 Sports Avenue, Cape Town, South Africa",
                Phone = "+27 21 123 4567",
                Email = "support@athleteconnect.com"
            };
        }
    }
}
