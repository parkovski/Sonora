#include "sonora.h"
#include "log.h"

using namespace sonora;

SNRAPI void SnrLogTrace(const char *s) {
  log::trace("{}", s);
}

SNRAPI void SnrLogDebug(const char *s) {
  log::debug("{}", s);
}

SNRAPI void SnrLogInfo(const char *s) {
  log::info("{}", s);
}

SNRAPI void SnrLogWarn(const char *s) {
  log::warn("{}", s);
}

SNRAPI void SnrLogError(const char *s) {
  log::error("{}", s);
}

SNRAPI void SnrLogCritical(const char *s) {
  log::critical("{}", s);
}
