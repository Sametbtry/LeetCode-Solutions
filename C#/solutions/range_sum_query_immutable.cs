namespace Solutions.RangeSumQueryImmutable;

public class NumArray
{
    private readonly int[] _prefix;

    public NumArray(int[] nums)
    {
        int n = nums.Length;
        _prefix = new int[n];

        if (n == 0) return;

        _prefix[0] = nums[0];

        for (int i = 1; i < n; i++) _prefix[i] = _prefix[i - 1] + nums[i];

    }

    public int SumRange(int left, int right)
    {
        if (left == 0) return _prefix[right];

        return _prefix[right] - _prefix[left - 1];
    }
}
