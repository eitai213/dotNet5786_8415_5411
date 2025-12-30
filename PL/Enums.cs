using System;
using System.Collections; // חובה!
using System.Collections.Generic;

namespace PL;

internal class TransportTypeCollection : IEnumerable
{
    // משתנה סטטי שמחזיק את כל ערכי ה-Enum
    static readonly IEnumerable<BO.TransportType> s_enums =
        (Enum.GetValues(typeof(BO.TransportType)) as IEnumerable<BO.TransportType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}


