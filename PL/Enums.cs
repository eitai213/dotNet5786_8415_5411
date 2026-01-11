using System;
using System.Collections; // חובה!
using System.Collections.Generic;

namespace PL;

public class TransportTypeCollection : IEnumerable
{
    // משתנה סטטי שמחזיק את כל ערכי ה-Enum
    static readonly IEnumerable<BO.TransportType> s_enums =
     Enum.GetValues(typeof(BO.TransportType))
         .Cast<BO.TransportType>() // המרה לטיפוס ספציפי כדי שנוכל לסנן
         .Where(t => t != BO.TransportType.All).Where(t => t != BO.TransportType.Motorcycle); // סינון הערך 'All'

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}


