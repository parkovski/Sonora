#include <catch2/catch_test_macros.hpp>
#include <string_view>
#include "../src/intervaltree.h"

using namespace sonora;

TEST_CASE("Interval tree", "[intervaltree]") {
  IntervalTree<std::string_view> tree;
#define MAKE_PAIR(a, b) #a ", " #b
#define INSERT(a, b) tree.insert(a, b, MAKE_PAIR(a, b))
  INSERT(1, 5);
  INSERT(2, 4);
  INSERT(4, 7);
  INSERT(3, 9);
  INSERT(1, 9);
  INSERT(4, 5);
  INSERT(8, 9);
  INSERT(5, 8);
  INSERT(5, 9);
#undef INSERT
#undef MAKE_PAIR

  int count = 0;
  for (auto i = tree.find(5); i != tree.end(); ++i) {
    ++count;
    REQUIRE(i->start_pos() <= 5);
    REQUIRE(i->end_pos() >= 5);
  }
  REQUIRE(count == 5);

  tree.shift(5, 5);
  auto inner = tree.find_inner(12, 15);
  REQUIRE(inner->start_pos() == 13);
  REQUIRE(inner->end_pos() == 14);
  REQUIRE(++inner == tree.end());

  count = 0;
  for (auto i = tree.find_overlap(12, 15); i != tree.end(); ++i) {
    ++count;
    REQUIRE(i->start_pos() < 15);
    REQUIRE(i->end_pos() > 12);
  }
  REQUIRE(count == 5);

  tree.shift(12, -3);
  count = 0;
  for (auto i = tree.find_equal(5, 12); i != tree.end(); ++i) {
    ++count;
  }
  REQUIRE(count == 2);
  tree.shift(0, 2);
  REQUIRE(tree.find(1) == tree.end());
}

TEST_CASE("Interval tree with duplicate nodes", "[intervaltree]") {
  IntervalTree<int> tree;
  tree.insert(1, 2, 1);
  tree.insert(1, 2, 2);
  tree.insert(1, 2, 3);

  auto it = tree.find_equal(1, 2);
  REQUIRE(**it == 1);
  REQUIRE(**(++it) == 2);
  REQUIRE(**(++it) == 3);
  REQUIRE(++it == tree.end());
}

TEST_CASE("Interval tree move nodes", "[intervaltree]") {
  IntervalTree<int> tree;
  tree.insert(0, 3, 0);
  tree.insert(1, 2, 1);
  tree.insert(1, 3, 2);
  tree.insert(1, 3, 3);
  tree.insert(4, 5, 4);
  tree.insert(2, 4, 5);

  auto it = tree.find(4);
  auto start_pos = it->start_pos();
  auto end_pos = it->end_pos() + 2;
  tree.move_node(it, start_pos, end_pos);

  {
    int start[] = { 0, 1, 1, 1, 2, 4 };
    int end[] = { 3, 2, 3, 3, 4, 7 };
    int data[] = { 0, 1, 2, 3, 5, 4 };
    size_t i = 0;
    for (auto it = tree.begin(); it != tree.end(); ++it, ++i) {
      REQUIRE(it->start_pos() == start[i]);
      REQUIRE(it->end_pos() == end[i]);
      REQUIRE(**it == data[i]);
    }
  }

  it = tree.find(0);
  start_pos = it->start_pos() + 2;
  end_pos = it->end_pos() + 2;
  tree.move_node(it, start_pos, end_pos);
  {
    int start[] = { 1, 1, 1, 2, 2, 4 };
    int end[] = { 2, 3, 3, 4, 5, 7 };
    int data[] = { 1, 2, 3, 5, 0, 4 };
    size_t i = 0;
    for (auto it = tree.begin(); it != tree.end(); ++it, ++i) {
      REQUIRE(it->start_pos() == start[i]);
      REQUIRE(it->end_pos() == end[i]);
      REQUIRE(**it == data[i]);
    }
  }
}
