import pytest
from solutions.MaxConsecutiveOnes import MaxConsecutiveOnes


@pytest.mark.parametrize(
    "nums, expected",
    [
        ([1, 1, 0, 1, 1, 1], 3),
        ([1, 0, 1, 1, 0, 1], 2),
        ([1, 1, 1, 0, 1], 3),
        ([0, 1, 1, 1, 0, 1, 1], 3),
        ([1, 0, 1, 0, 1], 1),
        ([1, 1, 1, 1], 4),
        ([0, 0, 0, 0], 0),
        ([1], 1),
        ([0], 0),
        ([], 0)
    ]
)
def test_find_max_consecutive_ones(nums, expected):
    solution = MaxConsecutiveOnes()
    assert solution.find_max_consecutive_ones(nums) == expected
