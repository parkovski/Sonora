#include <catch2/catch_test_macros.hpp>
#include "../src/pattern.h"

using namespace sonora;

constexpr unsigned PPQ = 96;

static void initialize_pattern(Pattern *pattern) {
  NoteData note;
  note.velocity = 127;
  note.note = 100;
  SnrPatternAddNote(pattern, 0, PPQ * 4, note);
  note.note = 98;
  SnrPatternAddNote(pattern, PPQ, PPQ * 3, note);
  note.note = 97;
  SnrPatternAddNote(pattern, PPQ * 2, PPQ * 2, note);
  note.note = 95;
  SnrPatternAddNote(pattern, PPQ * 3, PPQ, note);
  note.note = 93;
  SnrPatternAddNote(pattern, PPQ * 4, PPQ * 4, note);
}

TEST_CASE("Create pattern", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);

  int count = 0;
  for (auto it = pattern.data().begin(); it != pattern.data().end(); ++it) {
    ++count;
  }
  REQUIRE(count == 5);
}

TEST_CASE("Move one note", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  PatternSelection selection{&pattern};
  SnrPatternSelectionAddPoint(&selection, PPQ * 4, 93);
  SnrPatternSelectionMove(&selection, PPQ * 4, 0);
  auto it = pattern.data().find(PPQ * 10);
  REQUIRE(it != pattern.data().end());
  REQUIRE((*it)->note == 93);
}

TEST_CASE("Move range", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  PatternSelection selection{&pattern};
  SnrPatternSelectionAddRange(&selection, PPQ, PPQ * 2);
  SnrPatternSelectionMove(&selection, PPQ, 0);
  auto it = pattern.data().find(0);
  REQUIRE(it == pattern.data().end());
  it = pattern.data().find(PPQ);
  REQUIRE((it != pattern.data().end() && (*it)->note == 100));
  ++it;
  REQUIRE(it == pattern.data().end());
}

TEST_CASE("Move rect", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  PatternSelection selection{&pattern};
  SnrPatternSelectionAddRect(&selection, PPQ * 2, PPQ * 3, 97, 99);
  SnrPatternSelectionMove(&selection, PPQ * 8, 0);
  auto it = pattern.data().find(PPQ * 10);
  unsigned short notes[] = { 97, 98 };
  auto const in_notes = [notes, end = pattern.data().end()](auto it) -> bool {
    if (it == end) {
      return false;
    }
    for (auto i = 0; i < SNR_ARRAYLEN(notes); ++i) {
      if ((*it)->note == notes[i]) {
        return true;
      }
    }
    return false;
  };
  REQUIRE(in_notes(it));
  ++it;
  REQUIRE(in_notes(it));
  ++it;
  REQUIRE(it == pattern.data().end());
}

TEST_CASE("Delete notes", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  PatternSelection selection{&pattern};
  SnrPatternSelectionAddRect(&selection, PPQ * 2, PPQ * 3, 97, 99);
  SnrPatternSelectionDeleteNotes(&selection);
  auto it = pattern.data().begin();
  REQUIRE((*it)->note == 100);
  ++it;
  REQUIRE((*it)->note == 95);
  ++it;
  REQUIRE((*it)->note == 93);
  ++it;
  REQUIRE(it == pattern.data().end());
}
