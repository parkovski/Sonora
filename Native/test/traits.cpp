#include "../src/intervaltree.h"
#include <type_traits>

using namespace sonora::detail;

static_assert(std::is_same_v<if_noconst_same<int, int>::type, int>);
static_assert(std::is_same_v<if_noconst_same<int, const int>::type, int>);
static_assert(std::is_same_v<if_noconst_same<const int, int>::type, const int>);

static_assert(std::is_same_v<if_const<const int>::type, const int>);

static_assert(std::is_same_v<if_mutable<int>::type, int>);

static_assert(std::is_same_v<opposite_const<int>::type, const int>);
static_assert(std::is_same_v<opposite_const<const int>::type, int>);

template<typename T> struct test {};
static_assert(std::is_same_v<hoist_const<test<int>>::type, test<int>>);
static_assert(std::is_same_v<hoist_const<test<const int>>::type, const test<int>>);
