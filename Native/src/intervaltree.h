#pragma once

#include <algorithm>
#include <functional>
#include <type_traits>
#include <iterator>

namespace sonora {

namespace detail {

// Yields T if T and U are the same ignoring const.
template<typename T, typename U>
struct if_noconst_same {
};

// Specialization for same T.
template<typename T>
struct if_noconst_same<T, T> {
  using type = T;
};

// Specialization for U = const T.
template<typename T>
struct if_noconst_same<T, const T> {
  using type = T;
};

// Specialization for T = const U.
template<typename T>
struct if_noconst_same<const T, T> {
  using type = const T;
};

// Yields T if T and U are the same ignoring const.
template<typename T, typename U>
using if_noconst_same_t = typename if_noconst_same<T, U>::type;

// Yields T if T is const.
template<typename T>
struct if_const {
};

// Specialization for const T.
template<typename T>
struct if_const<const T> {
  using type = const T;
};

// Yields T if T is const.
template<typename T>
using if_const_t = typename if_const<T>::type;

// Yields T if T is not const.
template<typename T>
struct if_mutable {
  using type = T;
};

// Empty specialization for const T.
template<typename T>
struct if_mutable<const T> {
};

// Yields T if T is not const.
template<typename T>
using if_mutable_t = typename if_mutable<T>::type;

// Yields mutable T when T is const, const T otherwise.
template<typename T>
struct opposite_const {
  using type = const T;
};

// Specialization to map const T -> T.
template<typename T>
struct opposite_const<const T> {
  using type = T;
};

// Yields mutable T when T is const, const T otherwise.
template<typename T>
using opposite_const_t = typename opposite_const<T>::type;

// Resolves T<const U> to const T<U>.
template<typename T>
struct hoist_const {
};

// No const: maps T<U> to T<U>.
template<template<typename> typename T, typename U>
struct hoist_const<T<U>> {
  using type = T<U>;
};

// Maps T<const U> to const T<U>.
template<template<typename> typename T, typename U>
struct hoist_const<T<const U>> {
  using type = const T<U>;
};

template<typename T>
using hoist_const_t = typename hoist_const<T>::type;

} // namespace detail

namespace intervaltree {

template<typename T>
class IntervalTree;

// Type of the node colors, either red or black.
typedef bool color_t;

// Black nodes may appear anywhere, as long the number of black nodes from
// the root to any null leaf remains the same for any path.
static constexpr color_t Black = false;

// Red nodes may not have red children.
static constexpr color_t Red = true;

// Red-black interval tree node.
template<typename T>
struct Node {
  /// Construct a new node with only the data field filled in.
  /// \param args The arguments to pass to the data constructor.
  template<typename... Args>
  explicit Node(Args &&...args)
    noexcept(std::is_nothrow_constructible_v<Args...>)
    : _data(std::forward<Args>(args)...)
  {}

  // Nodes cannot be moved or copied, so it is ok to hold pointers to their
  // inner data.

  Node(const Node &) = delete;
  Node &operator=(const Node &) = delete;
  Node(Node &&) = delete;
  Node &operator=(Node &&) = delete;

  // Recursively delete children.
  ~Node() {
    if (left()) {
      delete left();
    }
    if (right()) {
      delete right();
    }
  }

  // Removes references to this node's parent, left and right, but does _not_
  // remove their references to this.
  void unlink() {
    set_parent(nullptr);
    set_left(nullptr);
    set_right(nullptr);
  }

  // Update this node's subtree length by comparing its length and its
  // children's subtree lengths.
  bool update_max() {
    ptrdiff_t left_max;
    ptrdiff_t right_max;
    const ptrdiff_t my_max = length();

    if (left()) {
      left_max = left()->max_offset() + left()->offset();
    } else {
      left_max = 0;
    }

    if (right()) {
      right_max = right()->max_offset() + right()->offset();
    } else {
      right_max = 0;
    }

    auto max = std::max({my_max, left_max, right_max});

    if (max != _max_offset) {
      set_max_offset(max);
      return true;
    }

    return false;
  }

  // Keeps updating the subtree lengths of the parent until one of them
  // contains a length that is not dependent on the updated node's length.
  template<bool Inserting>
  void update_max_recursive() {
    bool updated = update_max();
    auto parent = this->parent();
    if (!updated || !parent) {
      return;
    }

    // When inserting, the ranges can only grow. When deleting, they can only
    // shrink.
    if constexpr (Inserting) {
      if (_max_offset - _offset > parent->_max_offset) {
        parent->template update_max_recursive<true>();
      }
    } else {
      if (_max_offset - _offset < parent->_max_offset) {
        parent->template update_max_recursive<false>();
      }
    }
  }

  Node *parent() const {
    return reinterpret_cast<Node *>(
      reinterpret_cast<size_t>(_parent) & static_cast<size_t>(-2)
    );
  }

  Node *set_parent(Node *new_parent) {
    size_t color_mask = reinterpret_cast<size_t>(_parent) & 1;
    _parent = reinterpret_cast<Node *>(
      reinterpret_cast<size_t>(new_parent) | color_mask
    );
    return new_parent;
  }

  Node *sibling() const {
    if (!parent()) {
      return nullptr;
    }
    if (parent()->left() == this) {
      return parent()->right();
    }
    return parent()->left();
  }

  Node *left() const {
    return _left;
  }

  bool is_left() const {
    return parent() && this == parent()->left();
  }

  Node *set_left(Node *new_left) {
    if (new_left) {
      new_left->set_parent(this);
    }
    return _left = new_left;
  }

  Node *right() const {
    return _right;
  }

  bool is_right() const {
    return parent() && this == parent()->right();
  }

  Node *set_right(Node *new_right) {
    if (new_right) {
      new_right->set_parent(this);
    }
    return _right = new_right;
  }

  size_t length() const {
    return _length;
  }

  void set_length(size_t new_length) {
    _length = new_length;
  }

  color_t color() const {
    return reinterpret_cast<size_t>(_parent) & 1;
  }

  void set_color(color_t new_color) {
    if (new_color == Red) {
      _parent = reinterpret_cast<Node *>(
        reinterpret_cast<size_t>(_parent) | 1
      );
    } else {
      _parent = reinterpret_cast<Node *>(
        reinterpret_cast<size_t>(_parent) & static_cast<size_t>(-2)
      );
    }
  }

  ptrdiff_t offset() const {
    return _offset;
  }

  void set_offset(ptrdiff_t new_offset) {
    _offset = new_offset;
  }

  ptrdiff_t max_offset() const {
    return _max_offset;
  }

  void set_max_offset(ptrdiff_t max_offset) {
    _max_offset = max_offset;
  }

  size_t parent_position(size_t position) const {
    return position - _offset;
  }

  size_t position(size_t parent_pos) const {
    return parent_pos + _offset;
  }

  void set_position(size_t parent_pos, size_t new_pos) {
    _offset = static_cast<ptrdiff_t>(new_pos) - parent_pos;
  }

  size_t max_pos(size_t position) const {
    return position + _max_offset;
  }

  void set_max_pos(size_t position, size_t max_position) {
    _max_offset = max_position - position;
  }

  const T &data() const & {
    return _data;
  }

  T &data() & {
    return _data;
  }

  T &&data() && {
    return std::move(_data);
  }

  template<typename = std::enable_if_t<std::is_move_assignable_v<T>>>
  void set_data(T &&new_data)
    noexcept(std::is_nothrow_move_assignable_v<T>)
  {
    _data = std::move(new_data);
  }

  template<typename = std::enable_if_t<std::is_copy_assignable_v<T>>>
  void set_data(const T &new_data)
    noexcept(std::is_nothrow_copy_assignable_v<T>)
  {
    _data = new_data;
  }

private:
  /// Parent node or null if root. LSB contains node color.
  Node *_parent = nullptr;
  /// Left child.
  Node *_left = nullptr;
  /// Right child.
  Node *_right = nullptr;
  /// Interval start position offset from parent's start.
  ptrdiff_t _offset = 0;
  /// Maximum offset of subtree relative to my position.
  ptrdiff_t _max_offset = 0;
  /// Interval length and node color.
  size_t _length = 0;
  /// Data
  T _data;
};

// Resolves Node<const T> to const Node<T>.
template<typename T>
using node_t = detail::hoist_const_t<Node<T>>;

// Key type returned from iterators, allowing access to interval and data.
// This type contains a lot of const_casts and looks suspicious. Unfortunately,
// C++'s const only goes so far. This is essentially a proxy type for node
// with additional information (the exact position), and the constness of the
// inner data is conveyed through the type parameter. Basically, we have four
// different possibilities:
// - Key<T>: The key itself may be modified, as well as the data it refers to.
// - const Key<T>: The key may not be modified, but the data may.
// - Key<const T>: The key may be modified, but the data may not.
// - const Key<const T>: Neither the key nor the data may be modified.
// The reasoning behind this is that iterators need to hold the additional
// position information and be able to hand it out, but don't allow the
// position to be manipulated directly. Therefore, an iterator will return a
// const Key<T> &, and a const_iterator will return a const Key<const T> &.
// All the "weird stuff" here around const exists to enable this behavior.
template<typename T>
struct Key {
  friend struct Key<detail::opposite_const_t<T>>;

  // Construct an invalid key.
  Key() noexcept
    : _node(nullptr)
  {}

  // Allow initialization from nullptr.
  Key(std::nullptr_t) noexcept
    : Key()
  {}

  // Construct a key with a node and absolute position for that node.
  Key(node_t<T> *node, size_t position) noexcept
    : _node(node), _position(position)
  {}

  Key(const Key &other) = default;

  Key &operator=(const Key &other) = default;

  // Assign from nullptr.
  Key &operator=(std::nullptr_t) noexcept {
    _node = nullptr;
    return *this;
  }

  bool operator==(const Key<const T> &other) const {
    return _node == other._node;
  }

  bool operator!=(const Key<const T> &other) const {
    return !(*this == other);
  }

  // The key is true if the node is valid, otherwise it is false.
  explicit operator bool() const {
    return _node != nullptr;
  }

  // The start position (inclusive) of the interval.
  size_t start_pos() const {
    return _position;
  }

  // The end position (exclusive) of the interval.
  size_t end_pos() const {
    return _position + _node->length();
  }

  // The length of the interval.
  size_t length() const {
    return _node->length();
  }

  // Determines if the node is on the parent's left.
  bool is_left() const {
    return _node->is_left();
  }

  // Determines if the node is on the parent's right.
  bool is_right() const {
    return _node->is_right();
  }

  // Gets the associated node.
  const node_t<T> *node() const {
    return _node;
  }

  node_t<T> *node() {
    return _node;
  }

  // Data accessor. Returns a const reference when T is const, and a mutable
  // reference otherwise.
  T &operator*() const {
    return const_cast<Key *>(this)->_node->data();
  }

  // Data accessor. Returns a const pointer when T is const, and a mutable
  // pointer otherwise.
  T *operator->() const {
    return &const_cast<Key *>(this)->_node->data();
  }

  // Conversion operator to allow using a const Key<T> & where a const
  // Key<const T> & is expected.
  template<typename U = T>
  operator const Key<const detail::if_mutable_t<U>> &() const {
    return *reinterpret_cast<const Key<const T> *>(this);
  }

  // Conversion from Key<T> & to Key<const T> &.
  template<typename U = T>
  operator Key<const detail::if_mutable_t<U>> &() {
    return *reinterpret_cast<Key<const T> *>(this);
  }

  // Gets the key for the parent of this node.
  Key parent() const {
    return {_node->parent(), _position - _node->offset()};
  }

  // Gets the key for the left child of this node.
  Key left() const {
    auto left = _node->left();
    if (!left) {
      return nullptr;
    }
    return {left, _position + left->offset()};
  }

  // Gets the key for the right child of this node.
  Key right() const {
    auto right = _node->right();
    if (!right) {
      return nullptr;
    }
    return {right, _position + right->offset()};
  }

private:
  node_t<T> *_node;
  size_t _position;
};

template<typename T>
class Iterator {
public:
  // Allow access to private members for conversion and comparison.
  friend class Iterator<detail::opposite_const_t<T>>;

  // Allow the tree to access the node and position.
  friend class IntervalTree<T>;
  friend class IntervalTree<const T>;

  typedef void difference_type;
  typedef Key<T> value_type;
  typedef Key<T> *pointer;
  typedef const Key<const T> *const_pointer;
  typedef Key<T> &reference;
  typedef const Key<const T> &const_reference;
  typedef std::bidirectional_iterator_tag iterator_category;

  // End (invalid) iterator constructor.
  explicit Iterator() = default;

  /// Iterator constructor for a node and absolute start position.
  /// \param node The initial node pointed to by this iterator.
  /// \param position The start position of \c node.
  explicit Iterator(node_t<T> *node, size_t position) noexcept
    : _key(node, position)
  {}

private:
  static size_t get_node_position(node_t<T> *node) noexcept {
    size_t position = node->offset();
    for (auto *parent = node->parent(); parent; parent = parent->parent()) {
      position += parent->offset();
    }
    return position;
  }

public:
  /// Iterator constructor for an arbitrary node in the tree.
  /// \param node The node pointed to by this iterator.
  explicit Iterator(node_t<T> *node) noexcept
    : _key(node, get_node_position(node))
  {}

  // Copy constructor
  Iterator(const Iterator &other) = default;

  // Conversion from iterator to const_iterator.
  template<typename U = T>
  Iterator(const Iterator<std::remove_const_t<detail::if_const_t<U>>> &other)
    noexcept
    : _key(other._key)
  {}

  // Copy assignment
  Iterator &operator=(const Iterator &other) = default;

  // Conversion from iterator to const_iterator.
  template<typename U = T>
  Iterator &operator=(
    const Iterator<std::remove_const_t<detail::if_const_t<U>>> &other
  )
    noexcept
  {
    _key = other._key;
    return *this;
  }

  virtual Iterator *clone() {
    return new Iterator{*this};
  }

  // Equality comparison against const or mutable iterators.
  template<typename U, typename = detail::if_noconst_same_t<T, U>>
  bool operator==(const Iterator<U> &other) const {
    return _key == other._key;
  }

  // Inequality comparison against const or mutable iterators.
  template<typename U, typename = detail::if_noconst_same_t<T, U>>
  bool operator!=(const Iterator<U> &other) const {
    return !(*this == other);
  }

  // Move to the next element.
  virtual Iterator &operator++() {
    if (!move_next()) {
      _key = nullptr;
    }
    return *this;
  }

  // Move to the next element, post-increment.
  Iterator operator++(int) {
    Iterator current = *this;
    ++*this;
    return current;
  }

  // Move to the previous element.
  virtual Iterator &operator--() {
    if (!move_prev()) {
      _key = nullptr;
    }
    return *this;
  }

  // Move to the previous element, post-decrement.
  Iterator operator--(int) {
    Iterator current = *this;
    --*this;
    return current;
  }

  reference &operator*() {
    return _key;
  }

  const_reference &operator*() const {
    return _key;
  }

  pointer operator->() {
    return &_key;
  }

  const_pointer operator->() const {
    return &_key;
  }

private:
  static bool always_true(const Key<T> &) {
    return true;
  }

protected:
  template<
    typename F,
    typename = std::enable_if_t<
      std::is_invocable_r_v<bool, F, const Key<T> &>
    >
  >
  [[nodiscard]] bool move_up_if(const F &condition) {
    auto parent = _key.parent();
    if (!parent || !condition(parent)) {
      return false;
    }

    _key = parent;
    return true;
  }

  [[nodiscard]] bool move_up() {
    return move_up_if(Iterator::always_true);
  }

  template<
    typename F,
    typename = std::enable_if_t<
      std::is_invocable_r_v<bool, F, const Key<T> &>
    >
  >
  [[nodiscard]] bool move_left_if(const F &condition) {
    auto left = _key.left();
    if (!left) {
      return false;
    }
    if (!condition(left)) {
      return false;
    }

    _key = left;
    return true;
  }

  [[nodiscard]] bool move_left() {
    return move_left_if(Iterator::always_true);
  }

  template<
    typename F,
    typename = std::enable_if_t<
      std::is_invocable_r_v<bool, F, const Key<T> &>
    >
  >
  [[nodiscard]] bool move_right_if(const F &condition) {
    auto right = _key.right();
    if (!right) {
      return false;
    }
    if (!condition(right)) {
      return false;
    }

    _key = right;
    return true;
  }

  [[nodiscard]] bool move_right() {
    return move_right_if(Iterator::always_true);
  }

  template<
    typename F,
    typename = std::enable_if_t<
      std::is_invocable_r_v<bool, F, const Key<T> &>
    >
  >
  [[nodiscard]] bool move_next_if(const F &condition) {
    auto key = _key;

    if (auto right = key.right(); right && condition(right)) {
      // If there is a right subtree, go all the way to its left side.
      key = right;
      auto left = key.left();
      while (left && condition(left)) {
        key = left;
        left = left.left();
      }
    } else {
      // No right subtree. To find the next node, go up until we are on
      // the left side of the parent. That parent node is the next node.
      while (key.is_right()) {
        key = key.parent();
      }
      auto parent = key.parent();
      if (!parent || !condition(parent)) {
        return false;
      }
      key = parent;
    }

    _key = key;
    return true;
  }

  [[nodiscard]] bool move_next() {
    return move_next_if(Iterator::always_true);
  }

  template<
    typename F,
    typename = std::enable_if_t<
      std::is_invocable_r_v<bool, F, const Key<T> &>
    >
  >
  [[nodiscard]] bool move_prev_if(const F &condition) {
    auto key = _key;

    // Do the same as move_next_if, but in reverse.
    if (auto left = key.left(); left && condition(left)) {
      key = left;
      auto right = key.right();
      while (right && condition(right)) {
        key = right;
        right = right.right();
      }
    } else {
      while (key.is_left()) {
        key = key.parent();
      }
      auto parent = key.parent();
      if (!parent || !condition(parent)) {
        return false;
      }
      key = parent;
    }

    _key = key;
    return true;
  }

  [[nodiscard]] bool move_prev() {
    return move_prev_if(Iterator::always_true);
  }

protected:
  // Key containing node and position.
  Key<T> _key;
};

template<typename T>
class SearchIteratorBase : public Iterator<T> {
  friend class SearchIteratorBase<detail::opposite_const_t<T>>;

protected:
  using typename Iterator<T>::difference_type;
  using typename Iterator<T>::value_type;
  using typename Iterator<T>::pointer;
  using typename Iterator<T>::reference;
  using typename Iterator<T>::iterator_category;

  /// \param node The node to start searching from.
  /// \param position The position of \c node.
  /// \param start The start of the search range.
  /// \param end The end of the search range.
  explicit SearchIteratorBase(node_t<T> *node, size_t position,
                              size_t start, size_t end) noexcept
    : Iterator<T>(node, position),
      _start(start),
      _end(end)
  {}

public:
  SearchIteratorBase(const SearchIteratorBase &) = default;

  // Construct a SearchIteratorBase<const T> from a SearchIteratorBase<T>.
  template<typename U = T>
  SearchIteratorBase(
    const SearchIteratorBase<std::remove_const_t<detail::if_const_t<U>>> &other
  )
    noexcept
    : Iterator<T>(other._node, other._position),
      _start(other._start),
      _end(other._end)
  {}

  SearchIteratorBase &operator=(const SearchIteratorBase &) = default;

  // Assign to a SearchIteratorBase<const T> from a SearchIteratorBase<T>.
  template<typename U = T>
  SearchIteratorBase &
  operator=(
    const SearchIteratorBase<std::remove_const_t<detail::if_const_t<U>>> &other
  ) noexcept {
    Iterator<T>::operator=(other);
    _start = other._start;
    _end = other._end;
    return *this;
  }

protected:
  size_t _start;
  size_t _end;
};

#define SONORA_IMPLEMENT_SEARCH_ITERATOR(Class)                                \
  public:                                                                      \
    friend class Class<detail::opposite_const_t<T>>;                           \
                                                                               \
    using typename SearchIteratorBase<T>::difference_type;                     \
    using typename SearchIteratorBase<T>::value_type;                          \
    using typename SearchIteratorBase<T>::pointer;                             \
    using typename SearchIteratorBase<T>::reference;                           \
    using typename SearchIteratorBase<T>::iterator_category;                   \
                                                                               \
    explicit Class(node_t<T> *node, size_t position, size_t start,             \
                   size_t end) noexcept                                        \
      : SearchIteratorBase<T>(node, position, start, end)                      \
    {                                                                          \
      if (node) {                                                              \
        find_first();                                                          \
      }                                                                        \
    }                                                                          \
                                                                               \
    /* Copy constructor */                                                     \
    Class(const Class &other) noexcept                                         \
      : SearchIteratorBase<T>(other)                                           \
    {}                                                                         \
                                                                               \
    /* Convert from iterator to const_iterator. */                             \
    template<typename U = T>                                                   \
    Class(const Class<std::remove_const_t<detail::if_const_t<U>>> &other)      \
      noexcept                                                                 \
      : SearchIteratorBase<T>(other)                                           \
    {}                                                                         \
                                                                               \
    /* Copy assignment */                                                      \
    Class &operator=(const Class &other) noexcept {                            \
      SearchIteratorBase<T>::operator=(other);                                 \
      return *this;                                                            \
    }                                                                          \
                                                                               \
    /* Convert from iterator to const_iterator. */                             \
    template<typename U = T>                                                   \
    Class &operator=(                                                          \
      const Class<std::remove_const_t<detail::if_const_t<U>>> &other           \
    ) noexcept                                                                 \
    {                                                                          \
      SearchIteratorBase<T>::operator=(other);                                 \
      return *this;                                                            \
    }                                                                          \
                                                                               \
    Iterator<T> *clone() override {                                            \
      return new Class{*this};                                                 \
    }                                                                          \
                                                                               \
    Class &operator++() override {                                             \
      auto const is_possible_search_node =                                     \
        [this](const Key<T> &key) {                                            \
          return this->is_possible_search_node(key);                           \
        };                                                                     \
                                                                               \
      while (this->move_next_if(is_possible_search_node)) {                    \
        if (is_match()) {                                                      \
          return *this;                                                        \
        }                                                                      \
      }                                                                        \
                                                                               \
      /* Nothing found. */                                                     \
      this->_key = nullptr;                                                    \
      return *this;                                                            \
    }                                                                          \
                                                                               \
    Class operator++(int) {                                                    \
      Class current = *this;                                                   \
      ++*this;                                                                 \
      return current;                                                          \
    }                                                                          \
                                                                               \
    Class &operator--() override {                                             \
      auto const is_possible_search_node =                                     \
        [this](const Key<T> &key) {                                            \
          return this->is_possible_search_node(key);                           \
        };                                                                     \
                                                                               \
      while (this->move_prev_if(is_possible_search_node)) {                    \
        if (is_match()) {                                                      \
          return *this;                                                        \
        }                                                                      \
      }                                                                        \
                                                                               \
      this->_key = nullptr;                                                    \
      return *this;                                                            \
    }                                                                          \
                                                                               \
    Class operator--(int) {                                                    \
      Class current = *this;                                                   \
      --*this;                                                                 \
      return current;                                                          \
    }                                                                          \
                                                                               \
  private:                                                                     \

// This iterator finds ranges that are equal to the search range.
template<typename T>
class EqualSearchIterator final : public SearchIteratorBase<T> {
  SONORA_IMPLEMENT_SEARCH_ITERATOR(EqualSearchIterator)

  // Rule out any nodes whose position is different from the start position or
  // whose max is too small.
  bool is_possible_search_node(const Key<T> &key) const {
    if (key.start_pos() != this->_start ||
        key.node()->max_pos(key.start_pos()) < this->_end) {
      return false;
    }

    return true;
  }

  // A match has to start and end exactly on the search range. We only need to
  // compare the end position, since we will only be looking at nodes with
  // equal start positions.
  bool is_match() const {
    return this->_key.end_pos() == this->_end;
  }

  void find_first() {
    // Find the top-most node with a matching start position.
    while (true) {
      if (this->_start < this->_key.start_pos()) {
        if (!this->move_left()) {
          this->_key = nullptr;
          return;
        }
      } else if (this->_start > this->_key.start_pos()) {
        if (!this->move_right()) {
          this->_key = nullptr;
          return;
        }
      } else {
        break;
      }
    }

    // If the whole subtree is too small, since this is the top-most node,
    // there is no match in the tree.
    if (this->_key.node()->max_pos(this->_key.start_pos()) < this->_end) {
      this->_key = nullptr;
      return;
    }

    using namespace std::placeholders;
    auto const is_possible_search_node = std::bind(
      &EqualSearchIterator::is_possible_search_node,
      this, _1
    );

    // There may be more than one node with the same start position, so first
    // move as far left as possible.
    while (this->move_left_if(is_possible_search_node)) {
    }

    // If we found it, this is the left-most one.
    if (is_match()) {
      return;
    }

    // If it wasn't found, look to the right.
    while (this->move_next_if(is_possible_search_node)) {
      if (is_match()) {
        return;
      }
    }

    // No match found.
    this->_key = nullptr;
  }
};

// This iterator finds ranges that are completely inside the search range.
template<typename T>
class InnerSearchIterator final : public SearchIteratorBase<T> {
  SONORA_IMPLEMENT_SEARCH_ITERATOR(InnerSearchIterator)

  // Based on starting at the lowest possible start and moving to eligible
  // higher nodes.
  bool is_possible_search_node(const Key<T> &key) {
    if (key.start_pos() < this->_start) {
      return key.node()->max_pos(key.start_pos()) > this->_start;
    }
    // If the current key is valid, we have to look at the next node.
    return this->_key.start_pos() < this->_end;
  }

  // Is the current interval inside the search interval?
  bool is_match() const {
    return this->_key.start_pos() >= this->_start &&
           this->_key.end_pos() <= this->_end;
  }

  void find_first() {
    // Find the left-most node that starts inside the search interval.
    while (true) {
      // On the left side of start: must move right if possible.
      if (this->_key.start_pos() < this->_start) {
        if (this->move_right_if([this](const Key<T> &key) {
                            return key.node()->max_pos(key.start_pos()) >
                                   this->_start;
                          })) {
          continue;
        }
        this->_key = nullptr;
        return;
      }

      // On the right side of end: must move left.
      if (this->_key.start_pos() >= this->_end) {
        if (this->move_left()) {
          continue;
        }
        this->_key = nullptr;
        return;
      }

      // Inside the interval. Move as far left as possible.
      if (!this->move_left_if([this](const Key<T> &key) {
                          return key.start_pos() >= this->_start;
                        })) {
        break;
      }
    }

    // We're inside the interval. Recursively search the left subtree, then look
    // at this, then the right subtree.
    auto top = this->_key;
    if (this->move_left()) {
      find_first();
      if (this->_key) {
        return;
      }
    }
    this->_key = top;
    if (is_match()) {
      return;
    }
    if (this->move_right()) {
      find_first();
    } else {
      this->_key = nullptr;
    }
  }
};

// This iterator finds ranges that overlap the search range at some point.
template<typename T>
class OverlapSearchIterator final : public SearchIteratorBase<T> {
  SONORA_IMPLEMENT_SEARCH_ITERATOR(OverlapSearchIterator)

  // For overlapping nodes, we have to look at any node starting before end
  // with a max after start.
  bool is_possible_search_node(const Key<T> &key) const {
    return this->_key.start_pos() < this->_end &&
           key.node()->max_pos(key.start_pos()) > this->_start;
  }

  // A match is any node that starts before the end of the search range and
  // ends after its start. We ruled out anything starting after the search
  // end already, so just compare to the start.
  bool is_match() const {
    return this->_key.start_pos() < this->_end &&
           this->_key.end_pos() > this->_start;
  }

  void find_first() {
    // Find the top-most node with an acceptable start and max.
    while (true) {
      if (this->_key.start_pos() >= this->_end) {
        if (this->move_left()) {
          continue;
        }
        this->_key = nullptr;
        return;
      }

      if (this->_key.node()->max_pos(this->_key.start_pos()) < this->_start) {
        this->_key = nullptr;
        return;
      }

      break;
    }

    // Find the left-most match.
    // TODO: This should be a BFS search, but operator++ needs to be modified.
    auto top = this->_key;
    if (this->move_left()) {
      find_first();
      if (this->_key) {
        return;
      }
    }
    this->_key = top;
    if (is_match()) {
      return;
    }
    if (this->move_right()) {
      find_first();
    } else {
      this->_key = nullptr;
    }
  }
};

// This iterator finds ranges that are fully outside the search range.
// NOTE: This is probably broken. Fix it if needed.
template<typename T>
class OuterSearchIterator final : public SearchIteratorBase<T> {
  SONORA_IMPLEMENT_SEARCH_ITERATOR(OuterSearchIterator)

  // For an outer range search, we only care about nodes starting before the
  // search start or after the search end.
  bool is_possible_search_node(const Key<T> &key) const {
    return key.start_pos() < this->_start ||
           key.start_pos() > this->_end;
  }

  // Checks whether the current node fully covers the search range. We already
  // excluded nodes after the start, so just compare with the end.
  bool is_match() const {
    if (this->_key.start_pos() < this->_start) {
      return this->_key.end_pos() < this->_start;
    } else if (this->_key.start_pos() > this->_end) {
      return true;
    } else {
      return false;
    }
  }

  // Find the left-most interval that satisfies the search.
  void find_first() {
    auto const search_length = this->_end - this->_start;

    // Start at the lowest node.
    while (this->move_left()) {
    }

    using namespace std::placeholders;
    auto const is_possible_search_node = std::bind(
      &OuterSearchIterator::is_possible_search_node,
      this, _1
    );

    // Is it the minimum possible?
    if (is_match()) {
      return;
    }

    // Not found yet. Is it to the right?
    while (this->move_next_if(is_possible_search_node)) {
      if (is_match()) {
        return;
      }
    }

    // Didn't find anything.
    this->_key = nullptr;
  }
};

#undef SONORA_IMPLEMENT_SEARCH_ITERATOR

template<typename T>
class IntervalTree {
public:
  using const_iterator = Iterator<const T>;
  using iterator = Iterator<T>;

  using const_search_iterator = SearchIteratorBase<const T>;
  using search_iterator = SearchIteratorBase<T>;

  // using const_outer_search_iterator = OuterSearchIterator<const T>;
  // using outer_search_iterator = OuterSearchIterator<T>;

  using const_inner_search_iterator = InnerSearchIterator<const T>;
  using inner_search_iterator = InnerSearchIterator<T>;

  using const_overlap_search_iterator = OverlapSearchIterator<const T>;
  using overlap_search_iterator = OverlapSearchIterator<T>;

  using const_equal_search_iterator = EqualSearchIterator<const T>;
  using equal_search_iterator = EqualSearchIterator<T>;

  using const_node_type = node_t<const T>;
  using node_type = node_t<T>;

  explicit IntervalTree() noexcept
    : _root(nullptr)
  {}

  IntervalTree(IntervalTree &&other) noexcept {
    *this = std::move(other);
  }

  IntervalTree &operator=(IntervalTree &&other) noexcept {
    _root = other._root;
    other._root = nullptr;
  }

  ~IntervalTree() {
    if (_root) {
      delete _root;
    }
  }

  // Returns an iterator over all elements in the tree, starting with the
  // left-most.
  iterator begin() {
    auto node = _root;
    size_t position = _root->offset();
    while (node->left()) {
      node = node->left();
      position += node->offset();
    }
    return iterator(node, position);
  }

  // Returns a const_iterator over all elements in the tree, starting with the
  // left-most.
  const_iterator begin() const {
    auto node = _root;
    size_t position = _root->offset();
    while (node->left()) {
      node = node->left();
      position += node->offset();
    }
    return const_iterator(node, position);
  }

  // Returns a const_iterator over all elements in the tree, starting with the
  // left-most.
  const_iterator cbegin() const {
    return begin();
  }

  // Returns a past-the-end iterator.
  iterator end() {
    return iterator();
  }

  // Returns a past-the-end const_iterator.
  const_iterator end() const {
    return const_iterator();
  }

  // Returns a past-the-end const_iterator.
  const_iterator cend() const {
    return end();
  }

  // Returns an iterator over all nodes that entirely overlap the range
  // [start, end).
  // outer_search_iterator find_outer(size_t start, size_t end) {
  //   return outer_search_iterator(_root, _root->offset(), start, end);
  // }

  // Returns a const_iterator over all nodes that entirely overlap the range
  // [start, end).
  // const_outer_search_iterator find_outer(size_t start, size_t end) const {
  //   return const_outer_search_iterator(_root, _root->offset(), start, end);
  // }

  // Returns an iterator over all nodes inside the range [start, end).
  inner_search_iterator find_inner(size_t start, size_t end) {
    return inner_search_iterator(_root, _root->offset(), start, end);
  }

  // Returns a const_iterator over all nodes inside the range [start, end).
  const_inner_search_iterator find_inner(size_t start, size_t end) const {
    return const_inner_search_iterator(_root, _root->offset(), start, end);
  }

  // Returns an iterator over nodes that overlap [start, end) at any point.
  overlap_search_iterator find_overlap(size_t start, size_t end) {
    return overlap_search_iterator(_root, _root->offset(), start, end);
  }

  // Returns a const_iterator over nodes that overlap [start, end) at any
  // point.
  const_overlap_search_iterator find_overlap(size_t start, size_t end) const {
    return const_overlap_search_iterator(_root, _root->offset(), start, end);
  }

  // Returns an iterator over nodes that contain position.
  overlap_search_iterator find(size_t position) {
    return find_overlap(position, position + 1);
  }

  // Returns an iterator over nodes that contain position.
  const_overlap_search_iterator find(size_t position) const {
    return find_overlap(position, position + 1);
  }

  // Returns an iterator over all nodes with the same range as the search
  // range.
  equal_search_iterator find_equal(size_t start, size_t end) {
    return equal_search_iterator(_root, _root->offset(), start, end);
  }

  // Returns a const_iterator over all nodes with the same range as the search
  // range.
  const_equal_search_iterator find_equal(size_t start, size_t end) const {
    return const_equal_search_iterator(_root, _root->offset(), start, end);
  }

  /// Insert an interval by constructing the data in place.
  /// \param start The start position of the interval (inclusive).
  /// \param end The end position of the interval (exclusive).
  /// \param args The arguments to pass to the data constructor.
  template<typename... Args>
  T &insert(size_t start, size_t end, Args &&...args) {
    return insert_node(start, end, new node_t<T>(std::forward<Args>(args)...));
  }

  /// Move a node to a new position.
  /// \param where An iterator pointing to the node to move.
  /// \param start The new start position.
  /// \param end The new end position.
  void move_node(const_iterator where, size_t start, size_t end) {
    auto *node = extract(where);
    insert_node(start, end, node);
  }

  /// Remove an interval from the tree.
  /// \param where An iterator pointing to the interval to remove.
  void erase(const_iterator where) {
    delete extract(where);
  }

  void clear() {
    delete _root;
    _root = nullptr;
  }

  /// Shifts intervals by inserting or removing space. Overlapping intervals
  /// are expanded or shortened. Intervals entirely inside removed space are
  /// removed from the tree.
  /// \param position The position to insert or remove space at.
  /// \param space The amount of space to insert if positive, or to remove if
  ///        negative.
  void shift(size_t position, ptrdiff_t space);

private:
  /// Shift the position of all nodes above a certain point.
  /// \param position The start point to apply the shift.
  /// \param shift The amount to add to or subtract from the positions.
  void shift_upper(size_t position, ptrdiff_t shift);

  // Adds an interval to the tree. Sets the node's position, offset, max,
  // parent, and color. Does not clear left and right for pre-existing nodes.
  T &insert_node(size_t start, size_t end, node_type *node);

  // Requires where != end. Removes the node from the tree and returns it.
  // Its parent, left, and right pointers are set to null.
  node_type *extract(const_iterator where);

  // When inserting a new node, fixes the tree to maintain red-black
  // properties.
  void fix_for_insert(node_type *node);

  // Do the final rotation to get rid of two red nodes in a row on the same
  // side (left->left or right->right).
  void fix_for_insert_rotate(node_type *node);

  // Fix the tree to maintain red-black properties after erasing a node.
  // Assumes node is black.
  void fix_for_erase(node_type *node);

  /// Fix offsets after a rotation.
  /// \param old_pivot The pivot.
  /// \param new_pivot The node rotated into the pivot's position.
  /// \param parent The previous parent of the pivot.
  /// \param child The node reparented from \c new_pivot to \c old_pivot.
  void fix_for_rotate(node_type *old_pivot, node_type *new_pivot,
                      node_type *parent, node_type *child);

  void rotate_left(node_type *pivot);

  void rotate_right(node_type *pivot);

  node_type *_root;
};

template<typename T>
void IntervalTree<T>::shift(size_t position, ptrdiff_t space) {
  if (!_root || space == 0 ||
      position >= static_cast<size_t>(_root->max_pos(_root->offset()))) {
    return;
  }

  auto end = this->end();
  if (space > 0) {
    // Inserting.
    // - Nodes containing position will have their length expanded.
    // - Nodes to the right of position will have their start position
    //   shifted right.

    // First shift everything right of position to the right.
    shift_upper(position + 1, space);

    // Now find all nodes overlapping position and grow them.
    for (auto it = find(position); it != end; ++it) {
      auto node = const_cast<node_type *>(it->node());
      node->set_length(it->length() + space);
      node->template update_max_recursive<true>();
    }
  } else {
    // Removing. Note space is negative in this case.
    // - Nodes inside [position, position - space) are removed.
    // - Nodes overlapping the interval on the left are shortened.
    // - Nodes overlapping the interval only on the right are shortened and
    //   are also shifted left.
    // - Nodes to the right of that interval are shifted left.
    size_t cut_end = position - space;

    // First remove inside nodes. Note the postfix increment - the order
    // of the tree is maintained, but we have to move the iterator before
    // removing the node it points to.
    for (auto it = find_inner(position, cut_end); it != end; erase(it++)) {
    }

    // Shorten the overlapping nodes and move nodes starting inside the
    // removal interval to its start. After this loop is complete, nothing
    // will be left that starts within the removal interval, so even though
    // some nodes may move by different distances, all nodes on their left
    // either start before the interval and are unaffected, or are also moved
    // left to the start of the interval.
    for (auto it = find_overlap(position, cut_end); it != end; ++it) {
      auto node = const_cast<node_type *>(it->node());
      auto length = node->length();

      if (it->start_pos() > position) {
        // Right overlap only.
        length -= cut_end - it->start_pos();
        node->set_length(length);

        // Adjust the offset and fix the child offsets.
        auto start_ofs = it->start_pos() - position;
        node->set_offset(node->offset() - start_ofs);
        if (auto left = node->left(); left) {
          left->set_offset(left->offset() + start_ofs);
        }
        if (auto right = node->right(); right) {
          right->set_offset(right->offset() + start_ofs);
        }

        node->template update_max_recursive<false>();
        continue;
      }

      if (it->end_pos() < cut_end) {
        // Left overlap only.
        length -= it->end_pos() - position;
      } else {
        // Both overlap.
        length += space;
      }
      node->set_length(length);
      node->template update_max_recursive<false>();
    }

    // Now the only thing left is to move nodes to the right of the interval
    // left by the interval distance.
    shift_upper(cut_end, space);
  }
}

template<typename T>
void IntervalTree<T>::shift_upper(size_t position, ptrdiff_t shift) {
  size_t current_pos = 0;
  auto node = _root;
  // Because node positions are represented as offsets from their parent,
  // we only need to add the shift amount to the highest nodes, and then
  // correct left children starting left of the position.
  do {
    current_pos += node->offset();
    if (current_pos < position) {
      node = node->right();
      continue;
    }

    node->set_offset(node->offset() + shift);
    // Don't update current_pos with the new offset here, as we still need
    // to correct nodes that may have crossed position but shouldn't.
    // Also don't update the max, because it is relative to self position.
    do {
      node = node->left();
      if (!node) {
        return;
      }
      current_pos += node->offset();
    } while (current_pos >= position);

    node->set_offset(node->offset() - shift);
    node = node->right();
  } while (node);
}

template<typename T>
T &IntervalTree<T>::insert_node(size_t start, size_t end, node_type *node) {
  size_t length = end - start;

  node->set_length(length);
  node->set_max_offset(length);

  if (!_root) {
    node->set_offset(start);
    node->set_parent(nullptr);
    node->set_color(Black);
    return (_root = node)->data();
  }

  // Find the appropriate leaf for the new node. Nodes are ordered by start
  // position.
  node_type *parent = _root;
  size_t position = 0;
  while (true) {
    position += parent->offset();

    if (start < position) {
      if (parent->left()) {
        parent = parent->left();
        continue;
      }
      parent->set_left(node);
      break;
    } else {
      if (parent->right()) {
        parent = parent->right();
        continue;
      }
      parent->set_right(node);
      break;
    }
  }

  node->set_offset(static_cast<ptrdiff_t>(start) - position);
  // Fix interval tracking.
  parent->template update_max_recursive<true>();
  // Fix red-black properties.
  fix_for_insert(node);

  return node->data();
}

template<typename T>
auto IntervalTree<T>::extract(IntervalTree<T>::const_iterator where)
  -> node_type *
{
  // We have a mutable reference to the tree, which has a mutable reference
  // to this node somewhere, we just don't want to go digging around trying
  // to find it.
  auto node = const_cast<node_type *>(where->node());
  auto position = where->start_pos();
  auto parent = node->parent();
  auto color = node->color();
  node_type *child;

  // To delete a node, we need to "move" it into a position where it has
  // no children. For a node with two children, we first move its successor
  // into its place, where the target node now has zero or one child.
  // For a node with one child, we then just move the child into its place.
  // Now the target node does not have any children and can be deleted.

  if (node->right() && node->left()) {
    // 2 children. Any node with a right child has a next node that is all
    // the way down the left subtree of that child - its left is empty.
    // Move the successor into the original node's place, and then move
    // the successor's child into the successor's place.
    ++where;
    auto next_node = const_cast<node_type *>(where->node());
    auto next_position = where->start_pos();
    child = next_node->right();

    if (child) {
      child->set_offset(child->offset() + next_node->offset());
    }

    auto next_parent = next_node->parent();
    if (parent) {
      if (parent->left() == node) {
        parent->set_left(next_node);
      } else {
        parent->set_right(next_node);
      }
      next_node->set_position(node->parent_position(position), next_position);
    } else {
      next_node->set_parent(nullptr);
      next_node->set_position(0, next_position);
      _root = next_node;
    }

    // It's possible that next_parent == node, so it's important that these
    // links get set before the ones on next_node below.
    if (next_node == next_parent->left()) {
      next_parent->set_left(child);
      parent = next_parent;
    } else {
      // If it's to the right, it has to be directly right of node, therefore
      // next_parent == node. The child, currently node's right, will be
      // moved under next_node.
      next_parent->set_right(child);
      parent = next_node;
    }

    next_node->set_color(color);

    auto left = node->left();
    next_node->set_left(left);
    if (left) {
      left->set_position(next_position, left->position(position));
      left->update_max();
    }

    auto right = node->right();
    next_node->set_right(right);
    if (right) {
      right->set_position(next_position, right->position(position));
      right->update_max();
    }

    // Because the removed node was above parent here, its subtree cannot
    // have gotten any smaller, but may have gotten larger. Nodes above
    // next_node may have smaller subtrees, however, but these recursive
    // calls will not overlap.
    parent->template update_max_recursive<true>();
    next_node->template update_max_recursive<false>();
  } else {
    // Zero or one child. Just move the child up to node's position.
    if (!(child = node->right())) {
      child = node->left();
    }
    // Move child into the place of node.
    if (parent) {
      if (node == parent->left()) {
        parent->set_left(child);
      } else {
        parent->set_right(child);
      }
      if (child) {
        child->set_offset(child->offset() + node->offset());
      }
      // Because a node was removed, the subtree length may now be smaller.
      parent->template update_max_recursive<false>();
    } else {
      _root = child;
      if (child) {
        child->set_parent(nullptr);
        child->set_offset(child->offset() + node->offset());
        child->update_max();
      }
    }
  }

  // Now node has zero or one child (child may be null). Replace it with
  // its child and fix the tree to maintain red-black properties.
  if (child && color == Black) {
    if (child->color() == Red) {
      child->set_color(Black);
    } else if (parent) {
      fix_for_erase(child);
    }
  }
  node->unlink();
  return node;
}

template<typename T>
void IntervalTree<T>::fix_for_insert(node_type *node) {
  auto parent = node->parent();

  if (!parent) {
    // Root must be black.
    node->set_color(Black);
    return;
  }

  // Assume we're inserting a red node to start with, so not to add a black
  // node to only one path.
  node->set_color(Red);

  if (parent->color() == Black) {
    // Red child of black parent: ok.
    return;
  }

  // We know there's a grandparent because parent is red, which the root
  // cannot be.
  auto grandparent = parent->parent();
  bool parent_is_left = parent == grandparent->left();
  auto uncle = parent_is_left ? grandparent->right() : grandparent->left();
  if (uncle && uncle->color() == Red) {
    // Parent, uncle, and node are red, therefore grandparent is black.
    // When a node becomes black, a higher up node must become red to
    // maintain the black node count property. But since grandparent was
    // black, its parent could have been red, which case we will have to
    // recursively fix that.
    parent->set_color(Black);
    uncle->set_color(Black);
    grandparent->set_color(Red);
    fix_for_insert(grandparent);
    return;
  }

  // Parent and node are red, but uncle and grandparent are black.
  // If node is on the inside (from grandparent, left then right or right
  // then left), we have to first rotate it to the outside of its parent so
  // that grandparent to child is a "straight line".
  // Then we can rotate around the grandparent and swap the new parent and
  // grandparent's colors to get rid of the double red.
  if (node == parent->right() && parent_is_left) {
    rotate_left(parent);
    fix_for_insert_rotate(parent);
  } else if (node == parent->left() && !parent_is_left) {
    rotate_right(parent);
    fix_for_insert_rotate(parent);
  } else {
    fix_for_insert_rotate(node);
  }
}

template<typename T>
void IntervalTree<T>::fix_for_insert_rotate(node_type *node) {
  auto parent = node->parent();
  auto grandparent = parent->parent();

  if (node == parent->left()) {
    rotate_right(grandparent);
  } else {
    rotate_left(grandparent);
  }

  // At this point, grandparent is at the same height as node, and they are
  // both children of parent. Parent and node are red, grandparent is
  // black.  Swap parent and grandparent's colors to satisfy the no double
  // red property.
  parent->set_color(Black);
  grandparent->set_color(Red);
}

template<typename T>
void IntervalTree<T>::fix_for_erase(node_type *node) {
  auto parent = node->parent();
  if (!parent) {
    return;
  }
  auto sibling = node->sibling();

  if (sibling->color() == Red) {
    parent->set_color(Red);
    sibling->set_color(Black);
    if (node == parent->left()) {
      rotate_left(parent);
    } else {
      rotate_right(parent);
    }
    parent = node->parent();
    sibling = node->sibling();
  }

  if (parent->color() == Black &&
      sibling->color() == Black &&
      (!sibling->left() || sibling->left()->color() == Black) &&
      (!sibling->right() || sibling->right()->color() == Black)) {
    sibling->set_color(Red);
    fix_for_erase(parent);
    return;
  }

  if (parent->color() == Red &&
      sibling->color() == Black &&
      (!sibling->left() || sibling->left()->color() == Black) &&
      (!sibling->right() || sibling->right()->color() == Black)) {
    sibling->set_color(Red);
    parent->set_color(Black);
    return;
  }

  if (sibling->color() == Black) {
    if (node == parent->left() &&
        (!sibling->right() || sibling->right()->color() == Black) &&
        (sibling->left() && sibling->left()->color() == Red)) {
      sibling->set_color(Red);
      sibling->left()->set_color(Black);
      rotate_right(sibling);
    } else if (node == parent->right() &&
               (!sibling->left() || sibling->left()->color() == Black) &&
               (sibling->right() && sibling->right()->color() == Red)) {
      sibling->set_color(Red);
      sibling->right()->set_color(Black);
      rotate_left(sibling);
    }
    parent = node->parent();
    sibling = node->sibling();
  }

  sibling->set_color(parent->color());
  parent->set_color(Black);
  if (node == parent->left()) {
    if (sibling->right()) {
      sibling->right()->set_color(Black);
    }
    rotate_left(parent);
  } else {
    if (sibling->left()) {
      sibling->left()->set_color(Black);
    }
    rotate_right(parent);
  }
}

template<typename T>
void IntervalTree<T>::fix_for_rotate(node_type *old_pivot,
                                     node_type *new_pivot,
                                     node_type *parent,
                                     node_type *child) {
  auto old_pivot_offset = old_pivot->offset();
  auto new_pivot_offset = new_pivot->offset();

  old_pivot->set_offset(-new_pivot_offset);
  new_pivot->set_offset(old_pivot_offset + new_pivot_offset);

  if (child) {
    child->set_offset(child->offset() + new_pivot_offset);
  }

  new_pivot->set_max_offset(old_pivot->max_offset() - new_pivot_offset);
  old_pivot->update_max();

  if (!parent) {
    (_root = new_pivot)->set_parent(nullptr);
  } else if (old_pivot == parent->left()) {
    parent->set_left(new_pivot);
  } else {
    parent->set_right(new_pivot);
  }
}

template<typename T>
void IntervalTree<T>::rotate_left(node_type *pivot) {
  auto new_pivot = pivot->right();
  auto parent = pivot->parent();
  auto child = pivot->set_right(new_pivot->left());
  new_pivot->set_left(pivot);

  fix_for_rotate(pivot, new_pivot, parent, child);
}

template<typename T>
void IntervalTree<T>::rotate_right(node_type *pivot) {
  auto new_pivot = pivot->left();
  auto parent = pivot->parent();
  auto child = pivot->set_left(new_pivot->right());
  new_pivot->set_right(pivot);

  fix_for_rotate(pivot, new_pivot, parent, child);
}

} // namespace intervaltree

using intervaltree::IntervalTree;

} // namespace sonora
