#include <stdio.h>
void printArray(int arr[], int size)
{
    printf("Array: ");
    for (int i = 0; i < size; i++)
    {
        printf("%d ", arr[i]);
    }
    printf("\n");
}
void replaceElement(int *nums, int numsSize, int val, int mainIndex, int currentIndex)
{
    if (currentIndex >= numsSize)
    {
        return;
    }


    if (nums[currentIndex] != val)
    {
        int number = nums[mainIndex];
        nums[mainIndex] = nums[currentIndex];
        nums[currentIndex] = number;
        return;
    }

    replaceElement(nums, numsSize, val, mainIndex, currentIndex + 1);
}

int removeElement(int *nums, int numsSize, int val)
{
    int k = 0;

    for (int i = 0; i < numsSize; i++)
    {
        int number = nums[i];

        if (number == val)
        {
            replaceElement(nums, numsSize, val, i, i + 1);
        }
    }

    for (int i = 0; i < numsSize; i++)
    {
        if (nums[i] != val)
        {
            k++;
        }
    }
    
    return k;
}

int main()
{
    int nums[] = {4,5};
    int numsSize = sizeof(nums) / sizeof(nums[0]);
    int val = 4;
    int k = removeElement(nums, numsSize, val);

    printArray(nums, numsSize);
    printf("k: %d", k);
    return 0;
}