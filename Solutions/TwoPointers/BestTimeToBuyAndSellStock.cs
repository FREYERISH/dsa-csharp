namespace Solutions.TwoPointers;

// Best Time to Buy and Sell Stock (Easy)
// https://leetcode.com/problems/best-time-to-buy-and-sell-stock/
// On LeetCode, the method is called: MaxProfit  (copy everything inside Solve)
//
// Before coding, say out loud: your approach, then time and space complexity.
//
// Hints (read one at a time, only if you're stuck for 20+ minutes):
//   1. You must buy before you sell.
//   2. Walk through the prices once. Remember the lowest price so far.
//   3. At each day, profit if sold today = price - lowest so far. Keep the best profit.
public class BestTimeToBuyAndSellStock
{
    public int Solve(int[] prices)
    {
        
        int minPrice  = int.MaxValue;
        int max = 0;


        foreach (int price in prices)
        {
            if (minPrice > price)
            {
                minPrice = price;
            }

            int profit = price - minPrice;
            if(profit > max)
            {
                max = profit;
            }
        }

        

        return max;
    }
}
