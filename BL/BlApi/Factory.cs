using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace BlApi
{
    /// <summary>
    /// מחלקת Factory של שכבת ה-BL.
    /// אחראית להחזיר מופע של שכבת הלוגיקה הראשית (IBl).
    /// </summary>
    public static class Factory
    {
        private static IBl? s_instance = null;
        /// <summary>
        /// מאפיין סטטי שמחזיר מופע פעיל של שכבת ה-BL.
        /// הפעולה get מוודא שיש רק מופע אחד כזה בכל ריצה
        /// </summary>
        public static IBl Get
        {
            get
            {
                if (s_instance == null)
                {
                    s_instance = new BlImplementation.Bl();
                }
                return s_instance;
            }
        }
    }
}

