#include <cassert>
#include <algorithm>
#include <ranges>
#include <vector>

void sort(std::ranges::random_access_range auto &numbers)
{
	using std::begin, std::end;
	auto const start{ begin(numbers) }, stop{ end(numbers) };

	// Super-time-inefficient bubble/insertion? sort
	// (But in-place!)
	// To do: replace with tim-type sort when I have time

	for (auto bdry{ start }; bdry < stop; ++bdry)
	{
		//Prior to bdry is sorted; after may have dragons
		for (auto ptr{ start }; ptr < bdry; ++ptr)
		{
			if (*ptr > *bdry)
			{
				//Move bdry to ptr, shifting others right
				auto rot{ bdry };
				while (rot > ptr)
				{
					using std::swap;
					auto const adj{ rot - 1 };
					swap(*rot, *adj);
					rot = adj;
				}
				//Can skip remainder of inner loop
				ptr = bdry;
			}
		}
	}
}

void test_sort()
{
	typedef std::vector<int> dt;
	dt test0{};
	sort(test0);
	assert(test0.empty());
	dt test1{ 42 };
	sort(test1);
	assert(size(test1) == 1 && test1[0] == 42);
	dt const exp2{ 1, 2 };
	dt test2{ exp2 };
	sort(test2);
	assert(exp2 == test2);
	dt test3{ 2, 1 };
	sort(test3);
	assert(exp2 == test3);
	dt const exp3{ 1, 2, 3 };
	dt test4{ 3, 1, 2 };
	sort(test4);
	assert(exp3 == test4);
	dt test5{ 2, 3, 1 };
	sort(test5);
	assert(exp3 == test5);
	dt const dupe{ 1,2,2,4 };
	dt test6{ 2,1,2,4 };
	sort(test6);
	assert(test6 == dupe);
	//Variable renames courtesy of Copilot suggestions
	{

		std::vector<int> test1{ 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5 };
		sort(test1);
		std::vector<int> expected1{ 1, 1, 2, 3, 3, 4, 5, 5, 5, 6, 9 };
		assert(test1 == expected1);
	}
	{
		std::vector<int> test2{ 5, 4, 3, 2, 1 };
		sort(test2);
		std::vector<int> expected2{ 1, 2, 3, 4, 5 };
		assert(test2 == expected2);
	}
	{
		std::vector<int> test3{ 1, 2, 3, 4, 5 };
		sort(test3);
		std::vector<int> expected3{ 1, 2, 3, 4, 5 };
		assert(test3 == expected3);
	}
}

auto sortAndFindMedian(std::ranges::random_access_range auto &numbers)
{
	sort(numbers);
	using std::ranges::size;
	auto const n{ size(numbers) };
	assert(n >= 1);
	return static_cast<std::decay_t<decltype(numbers[0])>>(
		(n % 2) ? numbers[n / 2] : (numbers[n / 2 - 1] + numbers[n / 2]) / 2.0
		);
}

void test_sortAndFindMedian()
{
	std::vector<int> numbers{ 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5 },
		numbers_sorted{ 1, 1, 2, 3, 3, 4, 5, 5, 5, 6, 9 };
	sortAndFindMedian(numbers);
	assert(numbers == numbers_sorted);

	std::vector<int> nil{};
	//sortAndFindMedian(nil); //Should assert
	
	std::vector<int> test0{ 0 };
	assert(sortAndFindMedian(test0) == 0);
	assert(size(test0) == 1);
	std::vector<int> test1{ 1, 2, 3 };
	assert(sortAndFindMedian(test1) == 2);
	std::vector<int> test2{ 3, 2, 1 };
	assert(sortAndFindMedian(test2) == 2);
	std::vector<int> test3{ 17, 2, 2, -8 };
	assert(sortAndFindMedian(test3) == 2);
	std::vector<int> test4{ 17, 2, 3, -8 };
	assert(sortAndFindMedian(test4) == 2);
	std::vector<double> test5{ 17, 2, 3, -8 };
	assert(sortAndFindMedian(test5) == 2.5);
}

auto main() -> int
{
	test_sort();
	test_sortAndFindMedian();
	return 0;
}