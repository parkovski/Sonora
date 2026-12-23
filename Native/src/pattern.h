#pragma once

#include "sonora.h"
#include "intervaltree.h"
#include <vector>

namespace sonora {

constexpr uint8_t MaxValidNote = 127;
constexpr uint8_t InvalidNote = 0xff;
constexpr uint8_t MaxChannel = 15;
constexpr uint8_t MaxVelocity = 127;

struct NoteData {
  uint32_t start;
  uint32_t length;
  uint8_t note;
  uint8_t channel;
  uint8_t velocity;
  bool muted;
};

struct Pattern {
  const IntervalTree<NoteData> &data() const noexcept {
    return _data;
  }

  IntervalTree<NoteData> &data() noexcept {
    return _data;
  }

private:
  IntervalTree<NoteData> _data;
};

// Set note_start to 0 and note_end to -1 to select everything within the
// iterator range.
struct PatternSelectionData {
  IntervalTree<NoteData>::iterator *start;
  IntervalTree<NoteData>::iterator *end;
  uint8_t note_start;
  uint8_t note_end;

  // Selects all notes within the iterator range.
  explicit PatternSelectionData(
    IntervalTree<NoteData>::iterator *start,
    IntervalTree<NoteData>::iterator *end
  )
    noexcept
    : start{start}
    , end{end}
    , note_start{0}
    , note_end{(uint8_t)-1}
  {}

  // Selects only notes falling within the iterator range and between
  // note_start and note_end.
  explicit PatternSelectionData(
    IntervalTree<NoteData>::iterator *start,
    IntervalTree<NoteData>::iterator *end,
    uint8_t note_start,
    uint8_t note_end
  ) noexcept
    : start{start}
    , end{end}
    , note_start{note_start}
    , note_end{note_end}
  {}

  PatternSelectionData(const PatternSelectionData &) = delete;
  PatternSelectionData(PatternSelectionData &&other)
    : start{other.start}
    , end{other.end}
    , note_start{other.note_start}
    , note_end{other.note_end}
  {
    other.start = nullptr;
    other.end = nullptr;
  }

  PatternSelectionData &operator=(const PatternSelectionData &) = delete;
  PatternSelectionData &operator=(PatternSelectionData &&) = delete;

  ~PatternSelectionData() {
    delete start;
    delete end;
  }
};

struct PatternSelection {
  explicit PatternSelection(Pattern *pattern) noexcept
    : _pattern{pattern}
  {}

  const Pattern &pattern() const noexcept {
    return *_pattern;
  }

  Pattern &pattern() noexcept {
    return *_pattern;
  }

  const std::vector<PatternSelectionData> &selections() const noexcept {
    return _selections;
  }

  void add(PatternSelectionData &&data) {
    _selections.emplace_back(std::move(data));
  }

private:
  Pattern *_pattern;
  std::vector<PatternSelectionData> _selections;
};

} // namespace sonora

SNRAPI sonora::Pattern *
SnrPatternNew();

SNRAPI void
SnrPatternFree(sonora::Pattern *pattern);

SNRAPI void
SnrPatternAddNote(sonora::Pattern *pattern, sonora::NoteData note);

SNRAPI void
SnrPatternDeleteNote(sonora::Pattern *pattern, uint32_t x, uint8_t y);

SNRAPI sonora::NoteData
SnrPatternHitTest(sonora::Pattern *pattern, uint32_t x, uint8_t y);

SNRAPI void
SnrPatternEnumNotes(
  sonora::Pattern *pattern,
  void (*callback)(sonora::NoteData note, void *userData),
  void *userData
);

SNRAPI void
SnrPatternEnumNotesInRect(
  sonora::Pattern *pattern,
  uint32_t x0,
  uint32_t x1,
  uint8_t y0,
  uint8_t y1,
  void (*callback)(sonora::NoteData note, void *userData),
  void *userData
);

SNRAPI sonora::PatternSelection *
SnrPatternSelectionNew(sonora::Pattern *pattern);

SNRAPI void
SnrPatternSelectionFree(sonora::PatternSelection *selection);

SNRAPI void
SnrPatternSelectionEnumNotes(
  sonora::PatternSelection *selection,
  void (*callback)(sonora::NoteData note, void *userData),
  void *userData
);

SNRAPI void
SnrPatternSelectionAddPoint(sonora::PatternSelection *selection, uint32_t x,
                            uint8_t y);

SNRAPI void
SnrPatternSelectionAddRange(sonora::PatternSelection *selection, uint32_t x0,
                            uint32_t x1);

SNRAPI void
SnrPatternSelectionAddRect(sonora::PatternSelection *selection, uint32_t x0,
                           uint32_t x1, uint8_t y0, uint8_t y1);

SNRAPI void
SnrPatternSelectionMove(sonora::PatternSelection *selection, int32_t dx,
                        int8_t dy);

SNRAPI void
SnrPatternSelectionResize(sonora::PatternSelection *selection, int32_t dx);

SNRAPI void
SnrPatternSelectionDeleteNotes(sonora::PatternSelection *selection);
