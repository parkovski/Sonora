#include "pattern.h"
#include "intervaltree.h"

using namespace sonora;

SNRAPI Pattern *
SnrPatternNew() {
  return new Pattern;
}

SNRAPI void
SnrPatternFree(Pattern *pattern) {
  delete pattern;
}

SNRAPI void
SnrPatternAddNote(Pattern *pattern, NoteData note) {
  pattern->data().insert(note.start, note.start + note.length, note);
}

SNRAPI void
SnrPatternDeleteNote(sonora::Pattern *pattern, uint32_t x, uint8_t y) {
  auto it = pattern->data().find(x);
  for (; it != pattern->data().end(); ++it) {
    if ((*it)->note == y) {
      break;
    }
  }
  if (it != pattern->data().end()) {
    pattern->data().erase(it);
  }
}

SNRAPI NoteData
SnrPatternHitTest(Pattern *pattern, uint32_t x, uint8_t y) {
  for (auto it = pattern->data().find(x); it != pattern->data().end(); ++it) {
    if (y == (*it)->note) {
      return **it;
    }
  }
  return { .note = InvalidNote };
}

SNRAPI void
SnrPatternEnumNotes(
  Pattern *pattern,
  void (*callback)(NoteData note, void *userData),
  void *userData
) {
  for (auto it = pattern->data().begin(); it != pattern->data().end(); ++it) {
    callback(**it, userData);
  }
}

SNRAPI void
SnrPatternEnumNotesInRect(
  sonora::Pattern *pattern,
  uint32_t x0,
  uint32_t x1,
  uint8_t y0,
  uint8_t y1,
  void (*callback)(sonora::NoteData note, void *userData),
  void *userData
) {
  auto it = pattern->data().find_overlap(x0, x1);
  auto end = pattern->data().end();
  for (; it != end; ++it) {
    auto note = it->node()->data();
    if (note.note >= y0 && note.note < y1) {
      callback(note, userData);
    }
  }
}

SNRAPI PatternSelection *
SnrPatternSelectionNew(Pattern *pattern) {
  return new PatternSelection(pattern);
}

SNRAPI void
SnrPatternSelectionFree(PatternSelection *selection) {
  delete selection;
}

SNRAPI void
SnrPatternSelectionEnumNotes(
  PatternSelection *selection,
  void (*callback)(NoteData note, void *userData),
  void *userData
) {
  for (auto const &sel : selection->selections()) {
    auto *it = sel.start->clone();
    for (; *it != *sel.end; ++*it) {
      auto note = (*it)->node()->data();
      if (note.note >= sel.note_start && note.note < sel.note_end) {
        callback(note, userData);
      }
    }
  }
}

SNRAPI void
SnrPatternSelectionAddPoint(PatternSelection *selection, uint32_t x,
                            uint8_t y) {
  auto *it = new IntervalTree<NoteData>::overlap_search_iterator{
    selection->pattern().data().find(x)
  };
  auto *end = new IntervalTree<NoteData>::iterator{
    selection->pattern().data().end()
  };
  PatternSelectionData data{it, end, y, (uint8_t)(y + 1)};
  selection->add(std::move(data));
}

SNRAPI void
SnrPatternSelectionAddRange(PatternSelection *selection, uint32_t x0,
                            uint32_t x1) {
  auto *it = new IntervalTree<NoteData>::overlap_search_iterator{
    selection->pattern().data().find_overlap(x0, x1)
  };
  auto *end = new IntervalTree<NoteData>::iterator{
    selection->pattern().data().end()
  };
  PatternSelectionData data{it, end};
  selection->add(std::move(data));
}

SNRAPI void
SnrPatternSelectionAddRect(PatternSelection *selection, uint32_t x0,
                           uint32_t x1, uint8_t y0, uint8_t y1) {
  auto *it = new IntervalTree<NoteData>::overlap_search_iterator{
    selection->pattern().data().find_overlap(x0, x1)
  };
  auto *end = new IntervalTree<NoteData>::iterator{
    selection->pattern().data().end()
  };
  PatternSelectionData data{it, end, y0, y1};
  selection->add(std::move(data));
}

SNRAPI void
SnrPatternSelectionMove(PatternSelection *selection, int32_t dx, int8_t dy) {
  std::vector<intervaltree::Node<NoteData> *> nodes;

  for (auto const &sel : selection->selections()) {
    auto *it = sel.start->clone();
    for (; *it != *sel.end; ++*it) {
      auto note = (*it)->node()->data().note;
      if (note >= sel.note_start && note < sel.note_end) {
        (*it)->node()->data().note =
          (uint8_t)((int8_t)(*it)->node()->data().note + dy);
        if (dx) {
          nodes.emplace_back((*it)->node());
        }
      }
    }
    delete it;
  }

  for (auto *node : nodes) {
    auto it = intervaltree::Iterator<NoteData>{node};
    auto x0 = (uint32_t)((int32_t)it->start_pos() + dx);
    auto x1 = x0 + (uint32_t)node->length();
    selection->pattern().data().move_node(it, x0, x1);
    node->data().start = (uint32_t)((int32_t)node->data().start + dx);
  }
}

SNRAPI void
SnrPatternSelectionResize(PatternSelection *selection, int32_t dx) {
  std::vector<intervaltree::Node<NoteData> *> nodes;

  for (auto const &sel : selection->selections()) {
    auto *it = sel.start->clone();
    for (; *it != *sel.end; ++*it) {
      auto note = (*it)->node()->data().note;
      if (note >= sel.note_start && note < sel.note_end) {
        nodes.emplace_back((*it)->node());
      }
    }
    delete it;
  }

  for (auto *node : nodes) {
    auto it = intervaltree::Iterator<NoteData>{node};
    auto x0 = it->start_pos() + dx;
    auto x1 = x0 + node->length();
    selection->pattern().data().move_node(it, x0, x1);
    node->data().length = (uint32_t)((int32_t)node->data().length + dx);
  }
}

SNRAPI void
SnrPatternSelectionDeleteNotes(sonora::PatternSelection *selection) {
  std::vector<intervaltree::Node<NoteData> *> nodes;

  for (auto const &sel : selection->selections()) {
    auto *it = sel.start->clone();
    for (; *it != *sel.end; ++*it) {
      auto note = (*it)->node()->data().note;
      if (note >= sel.note_start && note < sel.note_end) {
        nodes.emplace_back((*it)->node());
      }
    }
    delete it;
  }

  for (auto *node : nodes) {
    auto it = intervaltree::Iterator<NoteData>{node};
    selection->pattern().data().erase(it);
  }
}
