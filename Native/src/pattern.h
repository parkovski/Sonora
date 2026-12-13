#pragma once

#include "sonora.h"
#include "intervaltree.h"
#include <vector>

namespace sonora {

struct NoteData {
  unsigned short note;
  unsigned char velocity;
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
struct SelectionData {
  IntervalTree<NoteData>::iterator *start;
  IntervalTree<NoteData>::iterator *end;
  unsigned short note_start;
  unsigned short note_end;

  // Selects all notes within the iterator range.
  explicit SelectionData(
    IntervalTree<NoteData>::iterator *start,
    IntervalTree<NoteData>::iterator *end
  )
    noexcept
    : start{start}
    , end{end}
    , note_start{0}
    , note_end{(unsigned short)-1}
  {}

  // Selects only notes falling within the iterator range and between
  // note_start and note_end.
  explicit SelectionData(
    IntervalTree<NoteData>::iterator *start,
    IntervalTree<NoteData>::iterator *end,
    unsigned short note_start,
    unsigned short note_end
  ) noexcept
    : start{start}
    , end{end}
    , note_start{note_start}
    , note_end{note_end}
  {}

  SelectionData(const SelectionData &) = delete;
  SelectionData(SelectionData &&other)
    : start{other.start}
    , end{other.end}
    , note_start{other.note_start}
    , note_end{other.note_end}
  {
    other.start = nullptr;
    other.end = nullptr;
  }

  SelectionData &operator=(const SelectionData &) = delete;
  SelectionData &operator=(SelectionData &&) = delete;

  ~SelectionData() {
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

  const std::vector<SelectionData> &selections() const noexcept {
    return _selections;
  }

  void add(SelectionData &&data) {
    _selections.emplace_back(std::move(data));
  }

private:
  Pattern *_pattern;
  std::vector<SelectionData> _selections;
};

} // namespace sonora

SNRAPI sonora::Pattern *
SnrPatternNew();

SNRAPI void
SnrPatternFree(sonora::Pattern *pattern);

SNRAPI void
SnrPatternDeleteNote(sonora::Pattern *pattern, uint32_t x, uint16_t y);

SNRAPI void
SnrPatternEnumNotes(
  sonora::Pattern *pattern,
  void (*callback)(uint32_t x, uint32_t length, sonora::NoteData note,
                   void *userData),
  void *userData
);

SNRAPI void
SnrPatternAddNote(sonora::Pattern *pattern, uint32_t start, uint32_t length,
                  sonora::NoteData data);

SNRAPI sonora::PatternSelection *
SnrPatternSelectionNew(sonora::Pattern *pattern);

SNRAPI void
SnrPatternSelectionFree(sonora::PatternSelection *selection);

SNRAPI void
SnrPatternSelectionEnumNotes(
  sonora::PatternSelection *selection,
  void (*callback)(uint32_t x, uint32_t length, sonora::NoteData note,
                   void *userData),
  void *userData
);


SNRAPI void
SnrPatternSelectionAddPoint(sonora::PatternSelection *selection, uint32_t x,
                            uint16_t y);

SNRAPI void
SnrPatternSelectionAddRange(sonora::PatternSelection *selection, uint32_t x0,
                            uint32_t x1);

SNRAPI void
SnrPatternSelectionAddRect(sonora::PatternSelection *selection, uint32_t x0,
                           uint32_t x1, uint16_t y0, uint16_t y1);

SNRAPI void
SnrPatternSelectionMove(sonora::PatternSelection *selection, int32_t dx,
                        int16_t dy);

SNRAPI void
SnrPatternSelectionResize(sonora::PatternSelection *selection, int32_t dx);

SNRAPI void
SnrPatternSelectionDeleteNotes(sonora::PatternSelection *selection);
