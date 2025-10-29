using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_11
{
    struct Quadrat
    {
        double k;
        double b;

        public Quadrat(double k, double b)
        {
            this.k = k;
            this.b = b;
        }
        public string Root()
        {
            double x = -(b/k);
            if (k == 0)
                return "Первый вводимый множитель k не может быть нулем";
            return $"Ответ: {x}";
        }
    }
}
