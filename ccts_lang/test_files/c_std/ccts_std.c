#include "ccts_std.h"

//SOURCE: https://www.geeksforgeeks.org/c/c-program-for-binary-search-recursive-and-iterative/
void* __get_from_binmap_ptr(__binmap_ptr_el (*lut_ptr)[], size_t lut_s,  __ID_t key) {
    __binmap_ptr_el lut[] = lut_ptr; 

	size_t left = 0, right = lut_s - 1;

	while (left <= right) {
		size_t mid = left + (right - left) / 2;

		if (lut[mid].id == key) {
			return lut[mid].data;
		}

		if (lut[mid].id < key) {
			left = mid + 1;
		}

		else {
			right = mid - 1;
		}
	}

	return NULL_PTR;
}


__field_offs_t  __get_from_offs_binmap(__binmap_offs_el (*lut_ptr)[], size_t lut_s,  __ID_t key) {
    __binmap_offs_el lut[] = *lut_ptr; 

	size_t left = 0, right = lut_s - 1;

	while (left <= right) {
		size_t mid = left + (right - left) / 2;

		if (lut[mid].id == key) {
			return lut[mid].data;
		}

		if (lut[mid].id < key) {
			left = mid + 1;
		}

		else {
			right = mid - 1;
		}
	}

	return NULL_OFFS;
}