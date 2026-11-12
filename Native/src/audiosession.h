#pragma once

#include "sonora.h"

namespace sonora {

struct AudioSession {
  explicit AudioSession(uint32_t sample_rate, uint32_t frames);
};

} // namespace sonora

SNRAPI sonora::AudioSession *
SnrAudioSessionNew(uint32_t sample_rate, uint32_t frames);

SNRAPI void SnrAudioSessionFree(sonora::AudioSession *session);
