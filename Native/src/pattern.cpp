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
SnrPatternEnumNotes(
  Pattern *pattern,
  void (*callback)(uint32_t x, uint32_t length, NoteData note, void *userData),
  void *userData
) {
  for (auto it = pattern->data().begin(); it != pattern->data().end(); ++it) {
    callback((uint32_t)it->start_pos(), (uint32_t)it->length(), **it, userData);
  }
}

SNRAPI void
SnrPatternAddNote(Pattern *pattern, uint32_t start, uint32_t length,
                  NoteData data) {
  pattern->data().insert(start, start + length, data);
}

SNRAPI void
SnrPatternDeleteNote(sonora::Pattern *pattern, uint32_t x, uint16_t y) {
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
  void (*callback)(uint32_t x, uint32_t length, NoteData note, void *userData),
  void *userData
) {
  for (auto const &sel : selection->selections()) {
    auto *it = sel.start->clone();
    for (; *it != *sel.end; ++*it) {
      auto note = (*it)->node()->data();
      if (note.note >= sel.note_start && note.note < sel.note_end) {
        callback((*it)->start_pos(), (*it)->length(), note, userData);
      }
    }
  }
}

SNRAPI void
SnrPatternSelectionAddPoint(PatternSelection *selection, uint32_t x,
                            uint16_t y) {
  auto *it = new IntervalTree<NoteData>::overlap_search_iterator{
    selection->pattern().data().find(x)
  };
  auto *end = new IntervalTree<NoteData>::iterator{
    selection->pattern().data().end()
  };
  SelectionData data{it, end, y, (uint16_t)(y + 1)};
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
  SelectionData data{it, end};
  selection->add(std::move(data));
}

SNRAPI void
SnrPatternSelectionAddRect(PatternSelection *selection, uint32_t x0,
                           uint32_t x1, uint16_t y0, uint16_t y1) {
  auto *it = new IntervalTree<NoteData>::overlap_search_iterator{
    selection->pattern().data().find_overlap(x0, x1)
  };
  auto *end = new IntervalTree<NoteData>::iterator{
    selection->pattern().data().end()
  };
  SelectionData data{it, end, y0, y1};
  selection->add(std::move(data));
}

SNRAPI void
SnrPatternSelectionMove(PatternSelection *selection, int32_t dx, int16_t dy) {
  std::vector<intervaltree::Node<NoteData> *> nodes;

  for (auto const &sel : selection->selections()) {
    auto *it = sel.start->clone();
    for (; *it != *sel.end; ++*it) {
      auto note = (*it)->node()->data().note;
      if (note >= sel.note_start && note < sel.note_end) {
        (*it)->node()->data().note += dy;
        if (dx) {
          nodes.emplace_back((*it)->node());
        }
      }
    }
    delete it;
  }

  for (auto *node : nodes) {
    auto it = intervaltree::Iterator<NoteData>{node};
    auto x0 = it->start_pos() + dx;
    auto x1 = x0 + node->length();
    selection->pattern().data().move_node(it, x0, x1);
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
