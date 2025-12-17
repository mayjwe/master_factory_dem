using master_factory_dem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace master_factory_dem.Services
{
    public class MaterialQuantity
    {
        public int Calculate(
            long productTypeId,
            long materialTypeId,
            int productQuantity,
            double param1,
            double param2)
        {
            if (productQuantity <= 0 || param1 <= 0 || param2 <= 0)
                return -1;

            var db = master_factoryEntities.GetContext();

            var productType = db.product_type.Find(productTypeId);
            var materialType = db.material_type.Find(materialTypeId);

            if (productType == null || materialType == null)
                return -1;

            if (productType.koefficient <= 0)
                return -1;

            if (!decimal.TryParse(materialType.procent, out decimal defectPercent) || defectPercent < 0)
                return -1;

            decimal basePerUnit = (decimal)param1 * (decimal)param2 * productType.koefficient;
            decimal totalWithDefect = basePerUnit * productQuantity * (1.0m + defectPercent / 100.0m);

            return (int)Math.Ceiling((double)totalWithDefect);
        }
    }
}