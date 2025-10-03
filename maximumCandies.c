#include <stdio.h>
#include <math.h>
#include <stdbool.h>

long long countPiles(int *candies, int candiesSize, int q)
{
    long long piles = 0;
    for (int i = 0; i < candiesSize; i++)
    {
        long long n = floor(candies[i] / q);
        piles += n;
    }

    return piles;
}

int maximumCandies(int *candies, int candiesSize, long long k)
{
    long long sum = 0;

    int left = 0;
    int right = 0;

    for (int i = 0; i < candiesSize; i++)
    {
        sum += candies[i];
        if (candies[i] > right)
        {
            right = candies[i];
        }
    }


    while (left < right)
    {
        int mid = (left + right + 1) / 2;


        if (countPiles(candies, candiesSize, mid) >= k)
        {
            left = mid;
        }
        else
        {
            right = mid - 1;
        }
    }

    return left;
}

int main()
{
    int candies[] = {5,8,6};
    int candiesSize = sizeof(candies) / sizeof(candies[0]);
    long long k = 3;
    int result = maximumCandies(candies, candiesSize, k);
    printf("%d", result);
    return 0;
}