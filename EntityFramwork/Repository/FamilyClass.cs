using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BinarryAss.EntityFramwork.Repository
{
    public class FamilyClass
    {
        private readonly IFamily _family;

        public FamilyClass(IFamily family)
        {
            _family = family;
        }


        /* --------------------------------------------------AddFamily-----------------------------------------------------*/
        public Family SetUpAddFamily()
        {
            return _family.AddFamily();
        }

        /* --------------------------------------------------DeleteFamilyById-----------------------------------------------------*/
        public string SetUpDeleteFamilyById()
        {
            return _family.DeleteFamilyById();
        }

        /* --------------------------------------------------UpdateFamily-----------------------------------------------------*/
        public void SetUpUpdateFamily()
        {
            _family.UpdateFamily();
        }

        /* --------------------------------------------------GetFamilyById-----------------------------------------------------*/
        public void SetUpGetFamilyById()
        {
            _family.GetFamilyById();
        }

        public void SetUpGetAllFamilies()
        {
            _family.GetAllFamilies();
        }
    }
}