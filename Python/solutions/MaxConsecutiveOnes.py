from typing import List


class MaxConsecutiveOnes:
    def find_max_consecutive_ones(self, nums: List[int]) -> int:
        control = 0
        counter = 0
        for num in nums:
            if num == 0:
                counter = 0
                continue
            counter += 1
            if control < counter:
                control = counter
        return control
