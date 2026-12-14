#include <catch2/catch_test_macros.hpp>
#include "../src/pattern.h"

using namespace sonora;

constexpr unsigned PPQ = 96;

static void initialize_pattern(Pattern *pattern) {
  NoteData note;
  note.velocity = 127;
  note.channel = 0;
  note.muted = false;

  note.note = 100;
  note.start = 0;
  note.length = PPQ * 4;
  SnrPatternAddNote(pattern, note);

  note.note = 98;
  note.start = PPQ;
  note.length = PPQ * 3;
  SnrPatternAddNote(pattern, note);

  note.note = 97;
  note.start = PPQ * 2;
  note.length = PPQ * 2;
  SnrPatternAddNote(pattern, note);

  note.note = 95;
  note.start = PPQ * 3;
  note.length = PPQ;
  SnrPatternAddNote(pattern, note);

  note.note = 93;
  note.start = PPQ * 4;
  note.length = PPQ * 4;
  SnrPatternAddNote(pattern, note);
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

TEST_CASE("Enumerate notes", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  std::vector<unsigned> notes;
  SnrPatternEnumNotes(
    &pattern,
    [](sonora::NoteData note, void *userData) {
      auto &notes = *static_cast<std::vector<unsigned> *>(userData);
      notes.emplace_back(note.note);
    },
    &notes
  );

  unsigned expected[] = { 100, 98, 97, 95, 93 };
  if (notes.size() != SNR_ARRAYLEN(expected)) {
    FAIL("notes contains the wrong amount of values");
  }
  for (int i = 0; i < SNR_ARRAYLEN(expected); ++i) {
    REQUIRE(notes[i] == expected[i]);
  }

  notes.clear();
  PatternSelection selection{&pattern};
  SnrPatternSelectionAddRange(&selection, PPQ * 2, PPQ * 3);
  SnrPatternSelectionEnumNotes(
    &selection,
    [](sonora::NoteData note, void *userData) {
      auto &notes = *static_cast<std::vector<unsigned> *>(userData);
      notes.emplace_back(note.note);
    },
    &notes
  );

  unsigned expected2[] = { 100, 98, 97 };
  if (notes.size() != SNR_ARRAYLEN(expected2)) {
    FAIL("notes contains the wrong amount of values");
  }
  for (int i = 0; i < SNR_ARRAYLEN(expected2); ++i) {
    REQUIRE(notes[i] == expected[i]);
  }
}

TEST_CASE("Delete one note", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  SnrPatternDeleteNote(&pattern, PPQ * 2, 97);

  auto it = pattern.data().begin();
  REQUIRE((*it)->note == 100);
  REQUIRE((*++it)->note == 98);
  REQUIRE((*++it)->note == 95);
  REQUIRE((*++it)->note == 93);
  REQUIRE(++it == pattern.data().end());
}

TEST_CASE("Delete does nothing when no note exists", "[pattern]") {
  Pattern pattern;
  initialize_pattern(&pattern);
  SnrPatternDeleteNote(&pattern, PPQ * 2, 93);

  auto it = pattern.data().begin();
  REQUIRE((*it)->note == 100);
  REQUIRE((*++it)->note == 98);
  REQUIRE((*++it)->note == 97);
  REQUIRE((*++it)->note == 95);
  REQUIRE((*++it)->note == 93);
  REQUIRE(++it == pattern.data().end());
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
  REQUIRE((*it)->start == PPQ * 8);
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
  uint8_t notes[] = { 97, 98 };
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
