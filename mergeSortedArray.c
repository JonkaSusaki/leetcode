#include <stdio.h>
#include <stdlib.h>
void printArray(int arr[], int size)
{
    printf("Array: ");
    for (int i = 0; i < size; i++)
    {
        printf("%d ", arr[i]);
    }
    printf("\n");
}

void merge(int *nums1, int nums1Size, int m, int *nums2, int nums2Size, int n)
{
    int p_nums1 = 0;
    int p_nums2 = 0

    
    for(int i = 0; i < nums1Size; i++){
        
    }
}

int main()
{
    int nums1[] = {1,2,3,0,0,0};
    int nums2[] = {2,5,6};
    merge(nums1, 6, 3, nums2, 3, 3);

    printArray(nums1, 6);
    return 0;
}