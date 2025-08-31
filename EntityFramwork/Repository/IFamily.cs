using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BinarryAss.EntityFramwork.Repository
{
    public interface IFamily
    {
        Family AddFamily();
        Family UpdateFamily();
        Family GetFamilyById();
        List<Family> GetAllFamilies(); 
        string DeleteFamilyById();
        
        
    }
}