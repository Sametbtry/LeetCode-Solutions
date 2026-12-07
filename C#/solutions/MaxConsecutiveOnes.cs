namespace LeetCodeSolutions.solutions;

public class MaxConsecutiveOnes
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        int control = 0;
        int counter = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0)
            {
                counter = 0;
                continue;
            }
            counter++;
            if (control < counter)
            {
                control = counter;
            }
        }
        return control;
    }
}