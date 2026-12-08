using System;
using System.Collections.Generic;
using System.Linq;

namespace WoWPriceLookup.Services
{
    public class PriceCalculationService
    {
        public decimal CalculateAverage(List<decimal> prices)
        {
            if (prices == null || prices.Count == 0)
                return 0;

            return prices.Average();
        }

        public decimal CalculateMedian(List<decimal> prices)
        {
            if (prices == null || prices.Count == 0)
                return 0;

            var sortedPrices = prices.OrderBy(x => x).ToList();
            int count = sortedPrices.Count;
            
            if (count % 2 == 0)
            {
                // Even number of elements - average of two middle values
                int midIndex1 = (count / 2) - 1;
                int midIndex2 = count / 2;
                return (sortedPrices[midIndex1] + sortedPrices[midIndex2]) / 2;
            }
            else
            {
                // Odd number of elements - middle value
                return sortedPrices[count / 2];
            }
        }

        public decimal GetMinPrice(List<decimal> prices)
        {
            if (prices == null || prices.Count == 0)
                return 0;

            return prices.Min();
        }

        public decimal GetMaxPrice(List<decimal> prices)
        {
            if (prices == null || prices.Count == 0)
                return 0;

            return prices.Max();
        }
    }
}