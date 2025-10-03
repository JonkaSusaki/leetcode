function longestNiceSubarray(nums) {
    let bitwiseResult = 0;
    let left = 0;
    let maxLength = 0;


    for (let i = 0; i < nums.length; i++) {
        while((bitwiseResult & nums[i]) !== 0) {
            bitwiseResult |= nums[left];
            left++;
        }


    }

    return nums
}
console.log(longestNiceSubarray([3, 1, 5, 4, 2]));